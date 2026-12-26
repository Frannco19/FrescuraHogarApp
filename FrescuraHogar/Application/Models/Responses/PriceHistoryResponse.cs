using Domain.Entities;
using Domain.Enums;

namespace Application.Models.Responses;

public class PriceHistoryResponse
{
    public required int Id { get; init; }
    public required DateTime Date { get; init; }
    public required PriceType PriceType { get; init; }

    /// <summary>Vacío cuando cambió el precio de venta.</summary>
    public required string? SupplierName { get; init; }

    public required decimal PreviousPrice { get; init; }
    public required Currency PreviousCurrency { get; init; }
    public required decimal NewPrice { get; init; }
    public required Currency Currency { get; init; }
    public required decimal? ExchangeRateUsed { get; init; }
    public required ChangeSource Source { get; init; }
    public required string? Reason { get; init; }
    public required string Username { get; init; }

    public static PriceHistoryResponse From(PriceHistory history) => new()
    {
        Id = history.Id,
        Date = history.CreatedAt,
        PriceType = history.PriceType,
        SupplierName = history.ProductSupplier?.Supplier?.BusinessName,
        PreviousPrice = history.PreviousPrice,
        PreviousCurrency = history.PreviousCurrency,
        NewPrice = history.NewPrice,
        Currency = history.Currency,
        ExchangeRateUsed = history.ExchangeRateUsed,
        Source = history.Source,
        Reason = history.Reason,
        Username = history.User!.Username
    };
}
