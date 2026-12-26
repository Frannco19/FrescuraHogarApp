using Domain.Entities;
using Domain.Enums;

namespace Application.Models.Responses;

/// <summary>Resultado de un movimiento: cómo quedó el stock y si hay que reponer.</summary>
public class StockChangeResponse
{
    public required int MovementId { get; init; }
    public required int ProductId { get; init; }
    public required string ProductName { get; init; }
    public required MovementType Type { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal CurrentStock { get; init; }
    public required decimal MinimumStock { get; init; }
    public required bool HasLowStock { get; init; }

    public static StockChangeResponse From(Product product, StockMovement movement) => new()
    {
        MovementId = movement.Id,
        ProductId = product.Id,
        ProductName = product.Name,
        Type = movement.Type,
        Quantity = movement.Quantity,
        CurrentStock = product.CurrentStock,
        MinimumStock = product.MinimumStock,
        HasLowStock = product.HasLowStock
    };
}
