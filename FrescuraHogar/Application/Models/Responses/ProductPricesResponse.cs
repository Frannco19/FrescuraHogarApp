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

    /// <summary>Cotización usada para comparar costos. Vacía si no hay costos en dólares o no se pudo obtener.</summary>
    public required ExchangeRateResponse? ExchangeRate { get; init; }

    public required List<SupplierCostResponse> Suppliers { get; init; }

    public static ProductPricesResponse From(
        Product product, IEnumerable<ProductSupplier> suppliers, ExchangeRateResponse? exchangeRate) => new()
    {
        ProductId = product.Id,
        ProductName = product.Name,
        SalePrice = product.SalePrice,
        PricingStrategy = product.PricingStrategy,
        StrategyValue = product.StrategyValue,
        ExchangeRate = exchangeRate,
        Suppliers = suppliers
            .Select(productSupplier => SupplierCostResponse.From(productSupplier, exchangeRate))
            .OrderBy(supplier => supplier.CostInPesos ?? decimal.MaxValue)
            .ToList()
    };
}

public class SupplierCostResponse
{
    public required int SupplierId { get; init; }
    public required string BusinessName { get; init; }
    public required string SupplierCode { get; init; }
    public required decimal Cost { get; init; }
    public required Currency Currency { get; init; }

    /// <summary>Permite comparar proveedores en distinta moneda. Vacío si falta la cotización.</summary>
    public required decimal? CostInPesos { get; init; }

    public required bool IsPreferred { get; init; }

    public static SupplierCostResponse From(
        ProductSupplier productSupplier, ExchangeRateResponse? exchangeRate) => new()
    {
        SupplierId = productSupplier.SupplierId,
        BusinessName = productSupplier.Supplier!.BusinessName,
        SupplierCode = productSupplier.SupplierCode,
        Cost = productSupplier.Cost,
        Currency = productSupplier.Currency,
        CostInPesos = productSupplier.Currency == Currency.ARS
            ? productSupplier.Cost
            : exchangeRate is null ? null : Math.Round(productSupplier.Cost * exchangeRate.Rate, 2),
        IsPreferred = productSupplier.IsPreferred
    };
}
