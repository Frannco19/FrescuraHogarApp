using Domain.Entities;
using Domain.Enums;

namespace Application.Models.Responses;

/// <summary>Precio de venta de un producto y lo que cobra cada proveedor.</summary>
public class ProductPricesResponse
{
    public required int ProductId { get; init; }
    public required string ProductName { get; init; }
    public required decimal SalePrice { get; init; }
    public required PricingStrategyType PricingStrategy { get; init; }
    public required decimal StrategyValue { get; init; }
    public required List<SupplierCostResponse> Suppliers { get; init; }

    public static ProductPricesResponse From(Product product, IEnumerable<ProductSupplier> suppliers) => new()
    {
        ProductId = product.Id,
        ProductName = product.Name,
        SalePrice = product.SalePrice,
        PricingStrategy = product.PricingStrategy,
        StrategyValue = product.StrategyValue,
        Suppliers = suppliers.Select(SupplierCostResponse.From).ToList()
    };
}

public class SupplierCostResponse
{
    public required int SupplierId { get; init; }
    public required string BusinessName { get; init; }
    public required string SupplierCode { get; init; }
    public required decimal Cost { get; init; }
    public required Currency Currency { get; init; }
    public required bool IsPreferred { get; init; }

    public static SupplierCostResponse From(ProductSupplier productSupplier) => new()
    {
        SupplierId = productSupplier.SupplierId,
        BusinessName = productSupplier.Supplier!.BusinessName,
        SupplierCode = productSupplier.SupplierCode,
        Cost = productSupplier.Cost,
        Currency = productSupplier.Currency,
        IsPreferred = productSupplier.IsPreferred
    };
}
