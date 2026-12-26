using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Tests.Entities;

public class ProductTests
{
    private const int UserId = 1;

    private static Product CreateProduct(decimal initialStock = 0)
    {
        var product = new Product("LAV-001", "Lavandina 1L", categoryId: 1, unitOfMeasure: "unidad", minimumStock: 5);

        if (initialStock > 0)
            product.RegisterEntry(initialStock, UserId);

        return product;
    }

    [Fact]
    public void RegisterExit_WithMoreThanAvailable_ThrowsAndKeepsStock()
    {
        var product = CreateProduct(initialStock: 10);

        var error = Assert.Throws<InsufficientStockException>(() => product.RegisterExit(11, UserId));

        Assert.Equal(10, error.AvailableStock);
        Assert.Equal(11, error.RequestedQuantity);
        Assert.Equal(10, product.CurrentStock);
    }

    [Fact]
    public void RegisterExit_OfAllStock_LeavesZero()
    {
        var product = CreateProduct(initialStock: 10);

        var movement = product.RegisterExit(10, UserId, "Venta");

        Assert.Equal(0, product.CurrentStock);
        Assert.Equal(MovementType.Exit, movement.Type);
        Assert.Equal(10, movement.Quantity);
        Assert.Equal(0, movement.ResultingStock);
        Assert.Equal(UserId, movement.UserId);
    }

    [Fact]
    public void RegisterEntry_AddsStockAndKeepsSupplier()
    {
        var product = CreateProduct(initialStock: 10);

        var movement = product.RegisterEntry(2.5m, UserId, supplierId: 7);

        Assert.Equal(12.5m, product.CurrentStock);
        Assert.Equal(12.5m, movement.ResultingStock);
        Assert.Equal(7, movement.SupplierId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Movements_WithNonPositiveQuantity_Throw(int quantity)
    {
        var product = CreateProduct(initialStock: 10);

        Assert.Throws<DomainValidationException>(() => product.RegisterEntry(quantity, UserId));
        Assert.Throws<DomainValidationException>(() => product.RegisterExit(quantity, UserId));
        Assert.Equal(10, product.CurrentStock);
    }

    [Theory]
    [InlineData(12, MovementType.PositiveAdjustment, 2)]
    [InlineData(7, MovementType.NegativeAdjustment, 3)]
    public void RegisterAdjustment_SetsCountedStock(int countedStock, MovementType expectedType, int expectedQuantity)
    {
        var product = CreateProduct(initialStock: 10);

        var movement = product.RegisterAdjustment(countedStock, UserId, "Recuento");

        Assert.Equal(countedStock, product.CurrentStock);
        Assert.Equal(expectedType, movement.Type);
        Assert.Equal(expectedQuantity, movement.Quantity);
    }

    [Fact]
    public void RegisterAdjustment_WithoutReason_ThrowsAndKeepsStock()
    {
        var product = CreateProduct(initialStock: 10);

        Assert.Throws<DomainValidationException>(() => product.RegisterAdjustment(8, UserId, " "));
        Assert.Equal(10, product.CurrentStock);
    }

    [Fact]
    public void UpdateSalePrice_ChangesPriceAndReturnsHistory()
    {
        var product = CreateProduct();
        product.UpdateSalePrice(1000, UserId, ChangeSource.Manual);

        var history = product.UpdateSalePrice(1200, UserId, ChangeSource.Manual, "Aumento");

        Assert.NotNull(history);
        Assert.Equal(1200, product.SalePrice);
        Assert.Equal(1000, history.PreviousPrice);
        Assert.Equal(1200, history.NewPrice);
        Assert.Equal(PriceType.Sale, history.PriceType);
        Assert.Null(history.ProductSupplierId);
    }
}
