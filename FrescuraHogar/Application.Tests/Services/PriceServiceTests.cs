using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Application.Services;
using Application.Strategies;
using Application.Tests.Fakes;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Tests.Services;

public class PriceServiceTests
{
    private readonly FakeExchangeRateService _exchangeRate = new();
    private readonly FakeSupplierRepository _suppliers = new();
    private readonly FakeProductRepository _products = new(new FakeCategoryRepository());
    private readonly PriceService _service;
    private readonly int _userId;
    private readonly int _productId;
    private readonly int _northId;
    private readonly int _southId;

    public PriceServiceTests()
    {
        var users = new FakeUserRepository();
        IPricingStrategy[] strategies =
            [new ManualPriceStrategy(), new PercentageMarginStrategy(), new FixedAmountStrategy()];
        _service = new PriceService(
            _products, _suppliers, new FakeProductSupplierRepository(_products, _suppliers),
            new FakePriceHistoryRepository(users), _exchangeRate, new FakeUnitOfWork(),
            new SalePriceCalculator(strategies));

        var user = new User("Franco", "admin@test.com", "hash", Role.Admin);
        var product = new Product("LAV-1", "Lavandina 1L", categoryId: 1, "unidad");
        var north = new Supplier("Mayorista Norte", "30111111111");
        var south = new Supplier("Mayorista Sur", "30222222222");
        users.Add(user);
        _products.Add(product);
        _suppliers.Add(north);
        _suppliers.Add(south);
        (_userId, _productId, _northId, _southId) = (user.Id, product.Id, north.Id, south.Id);
    }

    [Theory]
    [InlineData(PricingStrategyType.PercentageMargin, 40, 1400)]
    [InlineData(PricingStrategyType.FixedAmount, 300, 1300)]
    [InlineData(PricingStrategyType.Manual, 1999, 1999)]
    public async Task SetSalePrice_CalculatesWithTheChosenStrategy(
        PricingStrategyType strategy, int value, int expectedPrice)
    {
        await SetCost(_northId, 1000);

        var prices = await SetSalePrice(strategy, value);

        Assert.Equal(expectedPrice, prices.SalePrice);
        Assert.Equal(strategy, prices.PricingStrategy);
    }

    [Fact]
    public async Task CostChange_UpdatesSalePriceAndRecordsBothInHistory()
    {
        await SetCost(_northId, 1000);
        await SetSalePrice(PricingStrategyType.PercentageMargin, 40);

        var prices = await SetCost(_northId, 1200);

        Assert.Equal(1680, prices.SalePrice);
        var history = await _service.GetHistory(_productId);
        Assert.Equal(4, history.Count);
        Assert.Equal((PriceType.Sale, 1400m, 1680m), (history[0].PriceType, history[0].PreviousPrice, history[0].NewPrice));
        Assert.Equal((PriceType.Cost, 1000m, 1200m), (history[1].PriceType, history[1].PreviousPrice, history[1].NewPrice));
        Assert.Equal("Mayorista Norte", history[1].SupplierName);
        Assert.Equal("Franco", history[1].Username);
    }

    [Fact]
    public async Task CostChange_WithManualPrice_KeepsSalePrice()
    {
        await SetCost(_northId, 1000);
        await SetSalePrice(PricingStrategyType.Manual, 1500);

        Assert.Equal(1500, (await SetCost(_northId, 1200)).SalePrice);
    }

    [Fact]
    public async Task SameCostTwice_AddsNoHistory()
    {
        await SetCost(_northId, 1000);
        await SetCost(_northId, 1000);

        Assert.Single(await _service.GetHistory(_productId));
    }

    [Fact]
    public async Task Suppliers_AreSortedByCostAndOnlyThePreferredSetsThePrice()
    {
        await SetCost(_northId, 1000);
        await SetSalePrice(PricingStrategyType.PercentageMargin, 40);

        var prices = await SetCost(_southId, 900);
        Assert.Equal(1400, prices.SalePrice);
        Assert.Equal([_southId, _northId], prices.Suppliers.Select(s => s.SupplierId));
        Assert.Equal(_northId, prices.Suppliers.Single(s => s.IsPreferred).SupplierId);

        prices = await _service.SetPreferredSupplier(_productId, _southId, _userId);
        Assert.Equal(1260, prices.SalePrice);
        Assert.Equal(_southId, prices.Suppliers.Single(s => s.IsPreferred).SupplierId);
    }

    [Fact]
    public async Task SalePrice_IsRoundedToCents()
    {
        await SetCost(_northId, 10.15m);

        Assert.Equal(13.70m, (await SetSalePrice(PricingStrategyType.PercentageMargin, 35)).SalePrice);
    }

    [Fact]
    public async Task CalculatedPrice_WithoutSuppliers_Throws()
    {
        await Assert.ThrowsAsync<DomainValidationException>(
            () => SetSalePrice(PricingStrategyType.PercentageMargin, 40));
    }

    [Fact]
    public async Task RemoveSupplier_ThatSetsThePrice_ThrowsUntilPriceIsManual()
    {
        await SetCost(_northId, 1000);
        await SetSalePrice(PricingStrategyType.PercentageMargin, 40);

        await Assert.ThrowsAsync<DomainValidationException>(() => _service.RemoveSupplier(_productId, _northId));

        await SetSalePrice(PricingStrategyType.Manual, 1400);
        var prices = await _service.RemoveSupplier(_productId, _northId);
        Assert.Empty(prices.Suppliers);
        Assert.Equal(1400, prices.SalePrice);

        // Volver a cargar el costo reactiva el mismo vínculo.
        Assert.True(Assert.Single((await SetCost(_northId, 1100)).Suppliers).IsPreferred);
    }

    [Fact]
    public async Task SetSupplierCost_WithInvalidData_Throws()
    {
        var other = new Product("DET-1", "Detergente", categoryId: 1, "unidad");
        _products.Add(other);
        await SetCost(_northId, 1000);

        var request = new SupplierCostRequest { SupplierCode = "A-1", Cost = 500 };
        await Assert.ThrowsAsync<DuplicateEntityException>(
            () => _service.SetSupplierCost(other.Id, _northId, request, _userId));
        await Assert.ThrowsAsync<EntityNotFoundException>(
            () => _service.SetSupplierCost(_productId, 99, request, _userId));

        (await _suppliers.Get(_southId))!.Deactivate();
        await Assert.ThrowsAsync<DomainValidationException>(() => SetCost(_southId, 900));
    }

    [Fact]
    public async Task DollarCost_IsConvertedAndTheRateIsRecorded()
    {
        await SetCost(_northId, 2, Currency.USD);
        var prices = await SetSalePrice(PricingStrategyType.PercentageMargin, 40);
        Assert.Equal(4200, prices.SalePrice);

        // 2900 pesos es más barato que 2 dólares a 1500.
        prices = await SetCost(_southId, 2900);
        Assert.Equal([2900, 3000], prices.Suppliers.Select(s => s.CostInPesos));
        Assert.Equal(1500, prices.ExchangeRate!.Rate);

        var sale = (await _service.GetHistory(_productId)).First(h => h.PriceType == PriceType.Sale);
        Assert.Equal(1500, sale.ExchangeRateUsed);
    }

    [Fact]
    public async Task RecalculateDollarPrices_AppliesTheNewRateOnce()
    {
        await SetCost(_northId, 2, Currency.USD);
        await SetSalePrice(PricingStrategyType.PercentageMargin, 40);
        _exchangeRate.Rate = 1600;

        var updated = Assert.Single((await _service.RecalculateDollarPrices(_userId)).UpdatedProducts);
        Assert.Equal((4200m, 4480m), (updated.PreviousPrice, updated.NewPrice));
        Assert.Equal(ChangeSource.Api, (await _service.GetHistory(_productId))[0].Source);

        Assert.Empty((await _service.RecalculateDollarPrices(_userId)).UpdatedProducts);
    }

    [Fact]
    public async Task WithoutExchangeRate_OnlyCalculatedDollarPricesFail()
    {
        _exchangeRate.Rate = null;

        // Cargar el costo y poner un precio a mano no necesita la cotización.
        var prices = await SetCost(_northId, 2, Currency.USD);
        Assert.Null(Assert.Single(prices.Suppliers).CostInPesos);
        Assert.Equal(5000, (await SetSalePrice(PricingStrategyType.Manual, 5000)).SalePrice);

        await Assert.ThrowsAsync<ExternalServiceException>(
            () => SetSalePrice(PricingStrategyType.PercentageMargin, 40));
        Assert.Equal(5000, (await _products.Get(_productId))!.SalePrice);
    }

    [Fact]
    public async Task CalculatedPrice_ThatIsTooHigh_Throws()
    {
        await SetCost(_northId, 900_000_000);

        await Assert.ThrowsAsync<DomainValidationException>(
            () => SetSalePrice(PricingStrategyType.PercentageMargin, 40));
    }

    private Task<ProductPricesResponse> SetCost(int supplierId, decimal cost, Currency currency = Currency.ARS) =>
        _service.SetSupplierCost(
            _productId,
            supplierId,
            new SupplierCostRequest { SupplierCode = "A-1", Cost = cost, Currency = currency },
            _userId);

    private Task<ProductPricesResponse> SetSalePrice(PricingStrategyType strategy, decimal value) =>
        _service.SetSalePrice(_productId, new SalePriceRequest { Strategy = strategy, Value = value }, _userId);
}
