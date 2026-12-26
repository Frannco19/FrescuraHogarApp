using Application.Models.Requests;
using Application.Services;
using Application.Strategies;
using Domain.Enums;
using Infrastructure.Repository;
using Infrastructure.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests.Repository;

/// <summary>PriceService contra PostgreSQL: el índice del preferido y la transacción no se ven con fakes.</summary>
public class PriceServiceTests : IClassFixture<PostgreSqlFixture>
{
    private readonly PostgreSqlFixture _fixture;

    public PriceServiceTests(PostgreSqlFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task SetPreferredSupplier_SwapsBothWaysAndSavesPriceAndHistory()
    {
        await using var db = _fixture.CreateDbContext();
        var (productId, userId, supplierIds) = await CreateProductWithTwoSuppliers(db);

        // En los dos sentidos, porque el orden de los Id influye en el orden de los UPDATE.
        await CreateService(db).SetPreferredSupplier(productId, supplierIds[1], userId);
        await CreateService(db).SetPreferredSupplier(productId, supplierIds[0], userId);
        await CreateService(db).SetPreferredSupplier(productId, supplierIds[1], userId);

        await using var otherDb = _fixture.CreateDbContext();
        var prices = await CreateService(otherDb).GetPrices(productId);
        Assert.Equal(1260, prices.SalePrice);
        Assert.Equal(supplierIds[1], prices.Suppliers.Single(s => s.IsPreferred).SupplierId);

        // Dos costos iniciales, la estrategia y los tres cambios de preferido.
        var history = await CreateService(otherDb).GetHistory(productId);
        Assert.Equal(6, history.Count);
        Assert.Equal(2, history.Count(h => h.PriceType == PriceType.Cost && h.SupplierName is not null));
    }

    [Fact]
    public async Task SetPreferredSupplier_WhenTheSecondSaveFails_UndoesEverything()
    {
        await using var db = _fixture.CreateDbContext();
        var (productId, _, supplierIds) = await CreateProductWithTwoSuppliers(db);

        // Un usuario inexistente hace fallar el historial, después de quitar al preferido anterior.
        await Assert.ThrowsAsync<DbUpdateException>(
            () => CreateService(db).SetPreferredSupplier(productId, supplierIds[1], userId: 999_999));

        await using var otherDb = _fixture.CreateDbContext();
        var prices = await CreateService(otherDb).GetPrices(productId);
        Assert.Equal(1400, prices.SalePrice);
        Assert.Equal(supplierIds[0], prices.Suppliers.Single(s => s.IsPreferred).SupplierId);
    }

    private static async Task<(int ProductId, int UserId, int[] SupplierIds)> CreateProductWithTwoSuppliers(
        FrescuraHogarDbContext db)
    {
        var user = await TestData.CreateUser(db);
        var product = await TestData.CreateProduct(db);
        int[] supplierIds = [(await TestData.CreateSupplier(db)).Id, (await TestData.CreateSupplier(db)).Id];
        var service = CreateService(db);

        await service.SetSupplierCost(
            product.Id, supplierIds[0], new SupplierCostRequest { SupplierCode = "A-1", Cost = 1000 }, user.Id);
        await service.SetSupplierCost(
            product.Id, supplierIds[1], new SupplierCostRequest { SupplierCode = "B-1", Cost = 900 }, user.Id);
        await service.SetSalePrice(
            product.Id, new SalePriceRequest { Strategy = PricingStrategyType.PercentageMargin, Value = 40 }, user.Id);

        return (product.Id, user.Id, supplierIds);
    }

    private static PriceService CreateService(FrescuraHogarDbContext db) => new(
        new ProductRepository(db),
        new SupplierRepository(db),
        new ProductSupplierRepository(db),
        new PriceHistoryRepository(db),
        new UnitOfWork(db),
        [new ManualPriceStrategy(), new PercentageMarginStrategy(), new FixedAmountStrategy()]);
}
