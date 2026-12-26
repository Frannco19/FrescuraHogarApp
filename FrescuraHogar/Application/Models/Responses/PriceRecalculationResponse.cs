namespace Application.Models.Responses;

/// <summary>Precios de venta que cambiaron al aplicar la cotización.</summary>
public class PriceRecalculationResponse
{
    public required ExchangeRateResponse ExchangeRate { get; init; }
    public required List<UpdatedPriceResponse> UpdatedProducts { get; init; }
}

public record UpdatedPriceResponse(int ProductId, string ProductName, decimal PreviousPrice, decimal NewPrice);
