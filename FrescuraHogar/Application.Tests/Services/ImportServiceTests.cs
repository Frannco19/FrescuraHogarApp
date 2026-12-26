using Application.Interfaces;
using Application.Models;
using Application.Models.Requests;
using Application.Models.Responses;
using Application.Services;
using Application.Strategies;
using Application.Tests.Fakes;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Tests.Services;

public class ImportServiceTests
{
    private readonly FakeImporter _file = new();
    private readonly FakeProductRepository _products = new(new FakeCategoryRepository());
    private readonly PriceService _prices;
    private readonly ImportService _service;
    private readonly int _userId;
    private readonly int _supplierId;
    private readonly int _bleachId;
    private readonly int _soapId;

    public ImportServiceTests()
    {
        var users = new FakeUserRepository();
        var suppliers = new FakeSupplierRepository();
        var productSuppliers = new FakeProductSupplierRepository(_products, suppliers);
        var history = new FakePriceHistoryRepository(users);
        var exchangeRate = new FakeExchangeRateService();
        var unitOfWork = new FakeUnitOfWork();
        var calculator = new SalePriceCalculator(
            [new ManualPriceStrategy(), new PercentageMarginStrategy(), new FixedAmountStrategy()]);
        _prices = new PriceService(
            _products, suppliers, productSuppliers, history, exchangeRate, unitOfWork, calculator);
        _service = new ImportService(
            [_file], suppliers, _products, productSuppliers, history, exchangeRate, unitOfWork, calculator);

        var user = new User("Franco", "admin@test.com", "hash", Role.Admin);
        var supplier = new Supplier("Mayorista Norte", "30111111111");
        var bleach = new Product("LAV-1", "Lavandina 1L", categoryId: 1, "unidad");
        var soap = new Product("JAB-1", "Jabón en polvo", categoryId: 1, "kilo");
        users.Add(user);
        suppliers.Add(supplier);
        _products.Add(bleach);
        _products.Add(soap);
        (_userId, _supplierId, _bleachId, _soapId) = (user.Id, supplier.Id, bleach.Id, soap.Id);
    }

    [Fact]
    public async Task Preview_ShowsTheChangesWithoutApplyingThem()
    {
        await LinkBleach();
        _file.Rows = [Row(2, "A-1", 1200)];

        var row = Assert.Single((await Import(confirm: false)).Rows);

        Assert.Equal(ImportRowStatus.Updated, row.Status);
        Assert.Equal((1000m, 1200m, 20m), (row.PreviousCost, row.NewCost, row.CostChangePercent));
        Assert.Equal((1400m, 1680m), (row.PreviousSalePrice, row.NewSalePrice));
        Assert.Equal(1400, (await _prices.GetPrices(_bleachId)).SalePrice);
    }

    [Fact]
    public async Task Confirm_UpdatesLinksAndLeavesUnknownCodesOut()
    {
        await LinkBleach();
        _file.Rows =
        [
            Row(2, "A-1", 2, currency: "U$S"),
            Row(3, "A-2", 500, internalCode: "JAB-1"),
            Row(4, "ZZZ", 10)
        ];

        var result = await Import(confirm: true);

        Assert.True(result.Applied);
        Assert.Equal((1, 1, 1), (result.Updated, result.New, result.Skipped));
        Assert.Equal(1500, result.ExchangeRate!.Rate);
        Assert.Equal(4200, (await _prices.GetPrices(_bleachId)).SalePrice);
        Assert.Equal("A-2", Assert.Single((await _prices.GetPrices(_soapId)).Suppliers).SupplierCode);
        Assert.Equal((ChangeSource.Import, 1500m), await LastChange(_bleachId));

        // Importar la misma lista otra vez no cambia nada.
        Assert.Equal(2, (await Import(confirm: true)).Unchanged);
    }

    [Fact]
    public async Task Confirm_WithBadRows_ReportsEachOneAndAppliesNothing()
    {
        await LinkBleach();
        _file.Rows =
        [
            Row(2, "A-1", 1200),
            Row(3, "A-1", 1300),
            Row(4, "", 100),
            Row(5, "B-1", null),
            Row(6, "B-2", null, costText: "consultar"),
            Row(7, "B-3", 0),
            Row(8, "B-4", 100, currency: "EUR"),
            Row(9, "B-5", 100, internalCode: "NO-EXISTE"),
            Row(10, "B-6", 100, internalCode: "LAV-1"),
            Row(11, "B-7", 100, internalCode: "JAB-1"),
            Row(12, "B-8", 100, internalCode: "JAB-1")
        ];

        var result = await Import(confirm: true);

        Assert.False(result.Applied);
        Assert.Equal([3, 4, 5, 6, 7, 8, 9, 10, 12],
            result.Rows.Where(r => r.Status == ImportRowStatus.Error).Select(r => r.RowNumber));
        Assert.Equal("El código ya aparece en la fila 2.", result.Rows[1].Message);
        Assert.Equal("El costo \"consultar\" no es un número.", result.Rows[4].Message);
        Assert.Equal(1400, (await _prices.GetPrices(_bleachId)).SalePrice);
        Assert.Empty((await _prices.GetPrices(_soapId)).Suppliers);
    }

    [Fact]
    public async Task InactiveProductOrRemovedSupplier_IsSkipped()
    {
        await LinkBleach();
        await _prices.SetSalePrice(
            _bleachId, new SalePriceRequest { Strategy = PricingStrategyType.Manual, Value = 1400 }, _userId);
        await _prices.RemoveSupplier(_bleachId, _supplierId);
        (await _products.Get(_soapId))!.Deactivate();
        _file.Rows = [Row(2, "A-1", 1200), Row(3, "A-2", 500, internalCode: "JAB-1")];

        Assert.Equal(2, (await Import(confirm: true)).Skipped);
    }

    [Fact]
    public async Task UnsupportedOrEmptyFile_Throws()
    {
        await Assert.ThrowsAsync<DomainValidationException>(() => Import(confirm: false));
        await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.ImportPrices(_supplierId, "lista.pdf", Stream.Null, false, _userId));
    }

    private async Task LinkBleach()
    {
        await _prices.SetSupplierCost(
            _bleachId, _supplierId, new SupplierCostRequest { SupplierCode = "A-1", Cost = 1000 }, _userId);
        await _prices.SetSalePrice(
            _bleachId, new SalePriceRequest { Strategy = PricingStrategyType.PercentageMargin, Value = 40 }, _userId);
    }

    private async Task<(ChangeSource, decimal?)> LastChange(int productId)
    {
        var last = (await _prices.GetHistory(productId))[0];
        return (last.Source, last.ExchangeRateUsed);
    }

    private Task<ImportResponse> Import(bool confirm) =>
        _service.ImportPrices(_supplierId, "lista.fake", Stream.Null, confirm, _userId);

    private static PriceListRow Row(
        int number, string code, decimal? cost, string internalCode = "", string currency = "", string costText = "") =>
        new(number, code, internalCode, cost, costText, currency);

    private sealed class FakeImporter : IFileImporter
    {
        public List<PriceListRow> Rows { get; set; } = [];

        public bool CanRead(string fileName) => fileName.EndsWith(".fake");

        public List<PriceListRow> Read(Stream file) => Rows;
    }
}
