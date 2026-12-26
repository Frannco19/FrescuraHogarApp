namespace Application.Models.Responses;

/// <summary>Cotización del dólar oficial, en pesos.</summary>
/// <param name="Rate">Precio de venta: lo que cuesta comprar un dólar para pagarle al proveedor.</param>
/// <param name="Date">Cuándo se actualizó la cotización, en UTC.</param>
/// <param name="IsStale">El servicio no responde y esta es la última cotización conocida.</param>
public record ExchangeRateResponse(decimal Rate, DateTime Date, bool IsStale = false);
