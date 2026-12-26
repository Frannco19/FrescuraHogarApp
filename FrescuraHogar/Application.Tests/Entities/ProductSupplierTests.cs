using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Tests.Entities;

public class ProductSupplierTests
{
    private const int UserId = 1;

    private static ProductSupplier CreateProductSupplier() =>
        new(productId: 3, supplierId: 7, "A-100", cost: 500, Currency.ARS);

    [Fact]
    public void UpdateCost_ChangesCostAndReturnsHistory()
    {
        var productSupplier = CreateProductSupplier();

        var history = productSupplier.UpdateCost(2, Currency.USD, UserId, ChangeSource.Import);

        Assert.NotNull(history);
        Assert.Equal(2, productSupplier.Cost);
        Assert.Equal(Currency.USD, productSupplier.Currency);
        Assert.Equal(PriceType.Cost, history.PriceType);
        Assert.Equal(3, history.ProductId);
        Assert.Equal(500, history.PreviousPrice);
        Assert.Equal(Currency.ARS, history.PreviousCurrency);
        Assert.Equal(2, history.NewPrice);
        Assert.Equal(Currency.USD, history.Currency);
    }

    [Fact]
    public void UpdateCost_WithSameValue_ReturnsNoHistory()
    {
        var productSupplier = CreateProductSupplier();

        Assert.Null(productSupplier.UpdateCost(500, Currency.ARS, UserId, ChangeSource.Manual));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void UpdateCost_WithNonPositiveValue_ThrowsAndKeepsCost(int cost)
    {
        var productSupplier = CreateProductSupplier();

        Assert.Throws<DomainValidationException>(
            () => productSupplier.UpdateCost(cost, Currency.ARS, UserId, ChangeSource.Manual));
        Assert.Equal(500, productSupplier.Cost);
    }
}
