using Application.Models.Requests;
using Application.Services;
using Domain.Exceptions;
using Infrastructure.Repository;
using Infrastructure.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests.Repository;

/// <summary>StockService contra PostgreSQL, con varias personas moviendo el mismo producto.</summary>
public class StockServiceTests : IClassFixture<PostgreSqlFixture>
{
    private readonly PostgreSqlFixture _fixture;

    public StockServiceTests(PostgreSqlFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task SimultaneousExits_LoseNoUnitsAndNeverOversell()
    {
        await using var db = _fixture.CreateDbContext();
        var user = await TestData.CreateUser(db);
        var product = await TestData.CreateProduct(db, stock: 5);

        // Ocho ventas de una unidad a la vez, y solo hay cinco.
        var results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => TrySell(product.Id, user.Id)));

        Assert.Equal(5, results.Count(sold => sold));
        await using var dbFinal = _fixture.CreateDbContext();
        Assert.Equal(0, (await dbFinal.Products.SingleAsync(p => p.Id == product.Id)).CurrentStock);

        // La entrada inicial y las cinco ventas, cada una con un stock resultante distinto.
        var resulting = await dbFinal.StockMovements
            .Where(m => m.ProductId == product.Id).OrderByDescending(m => m.ResultingStock)
            .Select(m => m.ResultingStock).ToListAsync();
        Assert.Equal([5, 4, 3, 2, 1, 0], resulting);
    }

    [Fact]
    public async Task Adjustment_WhenStockChangedMeanwhile_FailsInsteadOfErasingTheSale()
    {
        await using var db = _fixture.CreateDbContext();
        var user = await TestData.CreateUser(db);
        var product = await TestData.CreateProduct(db, stock: 10);

        // db todavía recuerda 10 unidades cuando otra persona vende 2.
        await using (var otherDb = _fixture.CreateDbContext())
            await CreateService(otherDb).RegisterExit(product.Id, new StockExitRequest { Quantity = 2 }, user.Id);

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => CreateService(db).RegisterAdjustment(
            product.Id, new StockAdjustmentRequest { CountedStock = 9, Reason = "Recuento" }, user.Id));

        await using var dbFinal = _fixture.CreateDbContext();
        Assert.Equal(8, (await dbFinal.Products.SingleAsync(p => p.Id == product.Id)).CurrentStock);
    }

    private async Task<bool> TrySell(int productId, int userId)
    {
        await using var db = _fixture.CreateDbContext();

        try
        {
            await CreateService(db).RegisterExit(productId, new StockExitRequest { Quantity = 1 }, userId);
            return true;
        }
        catch (InsufficientStockException)
        {
            return false;
        }
    }

    private static StockService CreateService(FrescuraHogarDbContext db) => new(
        new ProductRepository(db), new SupplierRepository(db), new StockMovementRepository(db), new UnitOfWork(db));
}
