using System.Net.Http.Json;
using System.Text.Json;
using Application.Interfaces;
using Application.Models.Responses;
using Domain.Exceptions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;

namespace Infrastructure.ExternalApis;

/// <summary>
/// Consulta el dólar oficial en DolarApi. Si no responde, usa la última cotización conocida.
/// Los reintentos y el circuit breaker están en ResilienceExtensions.
/// </summary>
public class DolarApiClient : IExchangeRateService
{
    private const string OfficialRatePath = "v1/ambito/dolares/oficial";
    private const string CacheKey = "DolarApi.LastRate";

    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly DolarApiOptions _options;
    private readonly ILogger<DolarApiClient> _logger;

    public DolarApiClient(
        HttpClient httpClient,
        IMemoryCache cache,
        IOptions<DolarApiOptions> options,
        ILogger<DolarApiClient> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<ExchangeRateResponse> GetCurrent()
    {
        var last = _cache.Get<CachedRate>(CacheKey);

        if (last is not null && DateTime.UtcNow - last.FetchedAt < TimeSpan.FromMinutes(_options.CacheMinutes))
            return last.Rate;

        try
        {
            var rate = await FetchRate();

            // Se guarda sin vencimiento, para tenerla disponible si después la API se cae.
            _cache.Set(CacheKey, new CachedRate(rate, DateTime.UtcNow));
            return rate;
        }
        catch (Exception exception) when (IsServiceFailure(exception))
        {
            if (last is null)
                throw new ExternalServiceException("DolarApi", exception);

            _logger.LogWarning("DolarApi no responde ({Error}). Se usa la cotización del {Date:u}",
                exception.GetType().Name, last.Rate.Date);
            return last.Rate with { IsStale = true };
        }
    }

    private async Task<ExchangeRateResponse> FetchRate()
    {
        var quote = await _httpClient.GetFromJsonAsync<DolarApiQuote>(OfficialRatePath);

        // Una cotización vacía o en 0 dejaría todos los precios mal.
        return quote is { Venta: > 0 }
            ? new ExchangeRateResponse(quote.Venta, quote.FechaActualizacion.UtcDateTime)
            : throw new JsonException("DolarApi devolvió una cotización inválida.");
    }

    // ExecutionRejectedException es de Polly: circuito abierto o tiempo agotado.
    private static bool IsServiceFailure(Exception exception) =>
        exception is HttpRequestException or ExecutionRejectedException or TaskCanceledException or JsonException;

    private record CachedRate(ExchangeRateResponse Rate, DateTime FetchedAt);

    /// <summary>Respuesta de DolarApi. Los nombres están en español porque así los envía.</summary>
    private record DolarApiQuote(decimal Venta, DateTimeOffset FechaActualizacion);
}
