using Domain.Entities;
using Domain.Enums;

namespace Application.Models.Responses;

public class StockMovementResponse
{
    public required int Id { get; init; }
    public required DateTime Date { get; init; }
    public required MovementType Type { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal ResultingStock { get; init; }
    public required string? SupplierName { get; init; }
    public required string? Reason { get; init; }
    public required string Username { get; init; }

    public static StockMovementResponse From(StockMovement movement) => new()
    {
        Id = movement.Id,
        Date = movement.CreatedAt,
        Type = movement.Type,
        Quantity = movement.Quantity,
        ResultingStock = movement.ResultingStock,
        SupplierName = movement.Supplier?.BusinessName,
        Reason = movement.Reason,
        Username = movement.User!.Username
    };
}
