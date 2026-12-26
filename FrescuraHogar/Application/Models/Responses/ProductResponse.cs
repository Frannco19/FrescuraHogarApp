using Domain.Entities;
using Domain.Enums;

namespace Application.Models.Responses;

public class ProductResponse
{
    public required int Id { get; init; }
    public required string InternalCode { get; init; }
    public required string? Barcode { get; init; }
    public required string Name { get; init; }
    public required int CategoryId { get; init; }
    public required string CategoryName { get; init; }
    public required string UnitOfMeasure { get; init; }
    public required decimal SalePrice { get; init; }
    public required PricingStrategyType PricingStrategy { get; init; }
    public required decimal StrategyValue { get; init; }
    public required decimal CurrentStock { get; init; }
    public required decimal MinimumStock { get; init; }
    public required bool HasLowStock { get; init; }
    public required bool IsActive { get; init; }

    public static ProductResponse From(Product product, string categoryName) => new()
    {
        Id = product.Id,
        InternalCode = product.InternalCode,
        Barcode = product.Barcode,
        Name = product.Name,
        CategoryId = product.CategoryId,
        CategoryName = categoryName,
        UnitOfMeasure = product.UnitOfMeasure,
        SalePrice = product.SalePrice,
        PricingStrategy = product.PricingStrategy,
        StrategyValue = product.StrategyValue,
        CurrentStock = product.CurrentStock,
        MinimumStock = product.MinimumStock,
        HasLowStock = product.HasLowStock,
        IsActive = product.IsActive
    };
}
