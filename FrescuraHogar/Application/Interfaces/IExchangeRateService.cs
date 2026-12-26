using Application.Models.Responses;

namespace Application.Interfaces;

/// <summary>Da la cotización del dólar, sin que el resto del sistema sepa de qué API viene.</summary>
public interface IExchangeRateService
{
    /// <exception cref="Domain.Exceptions.ExternalServiceException">
    /// El servicio no responde y todavía no hay ninguna cotización guardada.
    /// </exception>
    Task<ExchangeRateResponse> GetCurrent();
}
