using Application.Interfaces;
using Application.Models.Responses;
using Domain.Exceptions;

namespace Application.Tests.Fakes;

public class FakeExchangeRateService : IExchangeRateService
{
    /// <summary>Null simula el servicio caído y sin ninguna cotización guardada.</summary>
    public decimal? Rate { get; set; } = 1500;

    public Task<ExchangeRateResponse> GetCurrent() => Rate is null
        ? throw new ExternalServiceException("DolarApi")
        : Task.FromResult(new ExchangeRateResponse(Rate.Value, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
}
