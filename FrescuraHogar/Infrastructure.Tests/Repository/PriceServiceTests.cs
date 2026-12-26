using System.Text;
using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Application.Services;
using Application.Strategies;
using Domain.Enums;
using Infrastructure.Importers;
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

    [Fact]
    public async Task RecalculateDollarPrices_OnlyChangesCalculatedPricesInDollars()
    {
        await using var db = _fixture.CreateDbContext();
        var (productId, userId, supplierIds) = await CreateProductWithTwoSuppliers(db);
        var service = CreateService(db);

        // El segundo proveedor pasa a dólares, pero el preferido sigue en pesos: no hay nada que recalcular.
        await service.SetSupplierCost(productId, supplierIds[1],
            new SupplierCostRequest { SupplierCode = "B-1", Cost = 2, Currency = Currency.USD }, userId);
        Assert.Empty((await service.RecalculateDollarPrices(userId)).UpdatedProducts);

        await service.SetPreferredSupplier(productId, supplierIds[1], userId);
        await db.Products.Where(p => p.Id == productId)
            .ExecuteUpdateAsync(update => update.SetProperty(p => p.SalePrice, 1));

        await using var otherDb = _fixture.CreateDbContext();
        var updated = Assert.Single((await CreateService(otherDb).RecalculateDollarPrices(userId)).UpdatedProducts);
        Assert.Equal((productId, 1m, 4200m), (updated.ProductId, updated.PreviousPrice, updated.NewPrice));

        var last = (await CreateService(otherDb).GetHistory(productId))[0];
        Assert.Equal((ChangeSource.Api, 1500m), (last.Source, last.ExchangeRateUsed));
    }

    [Fact]
    public async Task Import_PreviewSavesNothingAndConfirmSavesEverything()
    {
        await using var db = _fixture.CreateDbContext();
        var (productId, userId, supplierIds) = await CreateProductWithTwoSuppliers(db);
        var newProduct = await TestData.CreateProduct(db);
        var csv = $"Código;Código interno;Costo\nA-1;;1.200,50\nA-2;{newProduct.InternalCode};300\n";

        await using (var previewDb = _fixture.CreateDbContext())
        {
            var preview = await Import(previewDb, confirm: false);
            Assert.False(preview.Applied);
            Assert.Equal((1, 1, 0), (preview.Updated, preview.New, preview.Errors));
        }

        await using var otherDb = _fixture.CreateDbContext();
        Assert.Equal(1400, (await CreateService(otherDb).GetPrices(productId)).SalePrice);

        Assert.True((await Import(otherDb, confirm: true)).Applied);

        await using var dbFinal = _fixture.CreateDbContext();
        Assert.Equal(1680.70m, (await CreateService(dbFinal).GetPrices(productId)).SalePrice);
        Assert.All((await CreateService(dbFinal).GetHistory(productId)).Take(2),
            change => Assert.Equal(ChangeSource.Import, change.Source));
        Assert.True(Assert.Single((await CreateService(dbFinal).GetPrices(newProduct.Id)).Suppliers).IsPreferred);

        async Task<ImportResponse> Import(FrescuraHogarDbContext importDb, bool confirm) =>
            await CreateImportService(importDb).ImportPrices(
                supplierIds[0], "lista.csv", new MemoryStream(Encoding.UTF8.GetBytes(csv)), confirm, userId);
    }

    private sealed class FixedExchangeRate : IExchangeRateService
    {
        public Task<ExchangeRateResponse> GetCurrent() =>
            Task.FromResult(new ExchangeRateResponse(1500, DateTime.UtcNow));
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
        new FixedExchangeRate(),
        new UnitOfWork(db),
        CreateCalculator());

    private static ImportService CreateImportService(FrescuraHogarDbContext db) => new(
        [new CsvImporter()],
        new SupplierRepository(db),
        new ProductRepository(db),
        new ProductSupplierRepository(db),
        new PriceHistoryRepository(db),
        new FixedExchangeRate(),
        new UnitOfWork(db),
        CreateCalculator());

    private static SalePriceCalculator CreateCalculator() => new(
        [new ManualPriceStrategy(), new PercentageMarginStrategy(), new FixedAmountStrategy()]);
}
