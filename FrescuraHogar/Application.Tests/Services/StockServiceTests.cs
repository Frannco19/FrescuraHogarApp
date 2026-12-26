using Application.Models.Requests;
using Application.Models.Responses;
using Application.Services;
using Application.Tests.Fakes;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Tests.Services;

public class StockServiceTests
{
    private readonly FakeSupplierRepository _suppliers = new();
    private readonly StockService _service;
    private readonly Product _product;
    private readonly Supplier _supplier;
    private readonly int _userId;

    public StockServiceTests()
    {
        var users = new FakeUserRepository();
        var categories = new FakeCategoryRepository();
        var products = new FakeProductRepository(categories);
        _service = new StockService(
            products, _suppliers, new FakeStockMovementRepository(users, _suppliers), new FakeUnitOfWork());

        var user = new User("Ana", "ana@test.com", "hash", Role.Employee);
        var category = new Category("Limpieza");
        users.Add(user);
        categories.Add(category);
        _product = new Product("LAV-1", "Lavandina 1L", category.Id, "unidad", minimumStock: 5);
        _supplier = new Supplier("Mayorista Norte", "30111111111");
        products.Add(_product);
        _suppliers.Add(_supplier);
        _userId = user.Id;
    }

    [Fact]
    public async Task EveryChange_IsRecordedWithItsUserAndResultingStock()
    {
        await Enter(10, _supplier.Id);
        await Exit(3);
        await _service.RegisterAdjustment(
            _product.Id, new StockAdjustmentRequest { CountedStock = 6, Reason = "Rotura" }, _userId);

        var movements = (await _service.GetMovements(_product.Id, new PageRequest())).Items;
        Assert.Equal(
            [(MovementType.NegativeAdjustment, 1m, 6m), (MovementType.Exit, 3m, 7m), (MovementType.Entry, 10m, 10m)],
            movements.Select(m => (m.Type, m.Quantity, m.ResultingStock)));
        Assert.All(movements, m => Assert.Equal("Ana", m.Username));
        Assert.Equal("Mayorista Norte", movements[2].SupplierName);
    }

    [Fact]
    public async Task LowStock_AppearsWhenTheMinimumIsReached()
    {
        Assert.False((await Enter(6)).HasLowStock);
        Assert.Empty(await _service.GetLowStock());

        Assert.True((await Exit(1)).HasLowStock);
        Assert.Equal("Limpieza", Assert.Single(await _service.GetLowStock()).CategoryName);
    }

    [Fact]
    public async Task Exit_WithMoreThanAvailable_ThrowsAndRecordsNothing()
    {
        await Enter(2.5m);

        var error = await Assert.ThrowsAsync<InsufficientStockException>(() => Exit(3));

        Assert.Equal("Stock insuficiente de Lavandina 1L: hay 2,5 y se pidieron 3.", error.Message);
        Assert.Equal(1, (await _service.GetMovements(_product.Id, new PageRequest())).Total);
    }

    [Fact]
    public async Task InactiveProductOrSupplier_Throws()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Enter(1, supplierId: 99));

        _supplier.Deactivate();
        await Assert.ThrowsAsync<DomainValidationException>(() => Enter(1, _supplier.Id));

        _product.Deactivate();
        await Assert.ThrowsAsync<DomainValidationException>(() => Enter(1));
        Assert.Equal(0, _product.CurrentStock);
    }

    private Task<StockChangeResponse> Enter(decimal quantity, int? supplierId = null) =>
        _service.RegisterEntry(
            _product.Id, new StockEntryRequest { Quantity = quantity, SupplierId = supplierId }, _userId);

    private Task<StockChangeResponse> Exit(decimal quantity) =>
        _service.RegisterExit(_product.Id, new StockExitRequest { Quantity = quantity }, _userId);
}
