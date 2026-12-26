using Domain.Entities;
using Domain.Enums;
using Infrastructure.Repository;
using Infrastructure.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Tests.Repository;

public class PersistenceTests : IClassFixture<PostgreSqlFixture>
{
    private readonly PostgreSqlFixture _fixture;

    public PersistenceTests(PostgreSqlFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Migrations_CreateTheSevenTables()
    {
        await using var db = _fixture.CreateDbContext();

        var tables = await db.Database
            .SqlQuery<string>($"SELECT tablename::text AS \"Value\" FROM pg_tables WHERE schemaname = 'public'")
            .ToListAsync();

        string[] expected =
        [
            "Categories", "PriceHistory", "ProductSuppliers", "Products",
            "StockMovements", "Suppliers", "Users"
        ];
        Assert.Equal(expected, tables.Where(t => !t.StartsWith("__")).Order(StringComparer.Ordinal));
        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task UnitOfWork_SavesStockAndMovementTogether()
    {
        await using var db = _fixture.CreateDbContext();
        var user = await TestData.CreateUser(db);
        var product = await TestData.CreateProduct(db, stock: 10);

        new StockMovementRepository(db).Add(product.RegisterExit(2.5m, user.Id, "Venta"));
        await new UnitOfWork(db).SaveChangesAsync();

        await using var otherDb = _fixture.CreateDbContext();
        var saved = await new ProductRepository(otherDb).Get(product.Id);
        var (movements, total) = await new StockMovementRepository(otherDb).GetByProduct(product.Id, page: 1, pageSize: 1);

        Assert.Equal(7.5m, saved!.CurrentStock);
        Assert.NotNull(saved.UpdatedAt);
        Assert.Equal(2, total);
        var last = Assert.Single(movements);
        Assert.Equal(7.5m, last.ResultingStock);
        Assert.Equal(user.Username, last.User!.Username);
    }

    [Fact]
    public async Task SimultaneousSales_SecondFailsAndKeepsStock()
    {
        await using var db = _fixture.CreateDbContext();
        var user = await TestData.CreateUser(db);
        var product = await TestData.CreateProduct(db, stock: 10);

        await using var dbRegister1 = _fixture.CreateDbContext();
        await using var dbRegister2 = _fixture.CreateDbContext();
        var onRegister1 = await dbRegister1.Products.SingleAsync(p => p.Id == product.Id);
        var onRegister2 = await dbRegister2.Products.SingleAsync(p => p.Id == product.Id);

        dbRegister1.Add(onRegister1.RegisterExit(3, user.Id));
        dbRegister2.Add(onRegister2.RegisterExit(4, user.Id));

        await dbRegister1.SaveChangesAsync();
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => dbRegister2.SaveChangesAsync());

        // Tampoco quedó el movimiento de la venta que falló: solo la entrada y la primera salida.
        await using var dbFinal = _fixture.CreateDbContext();
        Assert.Equal(7, (await dbFinal.Products.SingleAsync(p => p.Id == product.Id)).CurrentStock);
        Assert.Equal(2, await dbFinal.StockMovements.CountAsync(m => m.ProductId == product.Id));
    }

    [Fact]
    public async Task Database_RejectsNegativeStock()
    {
        await using var db = _fixture.CreateDbContext();
        var product = await TestData.CreateProduct(db);

        // Se saltea el dominio a propósito, para probar la restricción de PostgreSQL.
        var error = await Assert.ThrowsAsync<PostgresException>(() =>
            db.Database.ExecuteSqlAsync($"UPDATE \"Products\" SET \"CurrentStock\" = -1 WHERE \"Id\" = {product.Id}"));

        Assert.Equal("CK_Products_CurrentStock", error.ConstraintName);
    }

    [Fact]
    public async Task ProductSupplier_CannotBeDuplicated()
    {
        await using var db = _fixture.CreateDbContext();
        var product = await TestData.CreateProduct(db);
        var supplier = await TestData.CreateSupplier(db);

        db.Add(new ProductSupplier(product.Id, supplier.Id, "A-1", 100, Currency.ARS));
        db.Add(new ProductSupplier(product.Id, supplier.Id, "A-2", 120, Currency.ARS));

        await AssertViolatesIndex(db, "IX_ProductSuppliers_ProductId_SupplierId");
    }

    [Fact]
    public async Task ProductSupplier_OnlyOneCanBePreferred()
    {
        await using var db = _fixture.CreateDbContext();
        var product = await TestData.CreateProduct(db);

        for (var i = 0; i < 2; i++)
        {
            var supplier = await TestData.CreateSupplier(db);
            var productSupplier = new ProductSupplier(product.Id, supplier.Id, "A-1", 100, Currency.ARS);
            productSupplier.MarkAsPreferred();
            db.Add(productSupplier);
        }

        await AssertViolatesIndex(db, "IX_ProductSuppliers_Preferred");
    }

    [Fact]
    public async Task CostChange_SavesHistoryWithBothCurrencies()
    {
        await using var db = _fixture.CreateDbContext();
        var user = await TestData.CreateUser(db);
        var product = await TestData.CreateProduct(db);
        var supplier = await TestData.CreateSupplier(db);
        var productSupplier = new ProductSupplier(product.Id, supplier.Id, "A-1", 500, Currency.ARS);
        db.Add(productSupplier);
        await db.SaveChangesAsync();

        var change = productSupplier.UpdateCost(2.35m, Currency.USD, user.Id, ChangeSource.Manual);
        new PriceHistoryRepository(db).Add(change!);
        await db.SaveChangesAsync();

        await using var otherDb = _fixture.CreateDbContext();
        var history = Assert.Single(await new PriceHistoryRepository(otherDb).GetByProduct(product.Id));
        Assert.Equal((500m, Currency.ARS), (history.PreviousPrice, history.PreviousCurrency));
        Assert.Equal((2.35m, Currency.USD), (history.NewPrice, history.Currency));
        Assert.Equal(productSupplier.Id, history.ProductSupplierId);
    }

    [Fact]
    public async Task Search_FiltersByTextAndPaginates()
    {
        await using var db = _fixture.CreateDbContext();
        await TestData.CreateProduct(db, "Trapo 100% algodón A");
        await TestData.CreateProduct(db, "Trapo 100% algodón B");
        await TestData.CreateProduct(db, "Trapo 100 fibras");
        var inactive = await TestData.CreateProduct(db, "Trapo 100% algodón C");
        inactive.Deactivate();
        await db.SaveChangesAsync();

        var (items, total) = await new ProductRepository(db).Search(
            null, "trapo 100%", includeInactive: false, page: 2, pageSize: 1);

        Assert.Equal(2, total);
        Assert.Equal("Trapo 100% algodón B", Assert.Single(items).Name);
    }

    [Fact]
    public async Task Categories_FindByNameIgnoringCaseAndDetectActiveProducts()
    {
        await using var db = _fixture.CreateDbContext();
        var repository = new CategoryRepository(db);
        var product = await TestData.CreateProduct(db);
        var category = (await repository.Get(product.CategoryId))!;

        Assert.Equal(category.Id, (await repository.GetByName($" {category.Name.ToUpper()} "))?.Id);
        Assert.True(await repository.HasActiveProducts(category.Id));

        product.Deactivate();
        await db.SaveChangesAsync();
        Assert.False(await repository.HasActiveProducts(category.Id));
    }

    [Fact]
    public async Task Users_FindsByEmailAndDetectsActiveAdmin()
    {
        await using var db = _fixture.CreateDbContext();
        var repository = new UserRepository(db);
        await TestData.CreateUser(db);
        Assert.False(await repository.ActiveAdminExists());

        var admin = new User("Jefe", "jefe@test.com", "hash", Role.Admin);
        repository.Add(admin);
        await db.SaveChangesAsync();
        Assert.True(await repository.ActiveAdminExists());
        Assert.Equal(admin.Id, (await repository.GetByEmail(" JEFE@test.com "))?.Id);

        admin.Deactivate();
        await db.SaveChangesAsync();
        Assert.False(await repository.ActiveAdminExists());
    }

    private static async Task AssertViolatesIndex(FrescuraHogarDbContext db, string indexName)
    {
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(indexName, Assert.IsType<PostgresException>(error.InnerException).ConstraintName);
    }
}
