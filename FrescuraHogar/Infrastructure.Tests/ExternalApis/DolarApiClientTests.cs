using System.Net;
using Application.Interfaces;
using Domain.Exceptions;
using Infrastructure.ExternalApis;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Tests.ExternalApis;

/// <summary>DolarApiClient con su configuración real de Polly y una DolarApi simulada.</summary>
public sealed class DolarApiClientTests : IDisposable
{
    private const string ValidQuote =
        """
        { "compra": 1480, "venta": 1530.5, "casa": "oficial", "nombre": "Oficial", "moneda": "USD",
          "variacion": 0.1, "fechaActualizacion": "2026-12-23T17:00:00.000Z" }
        """;

    private readonly FakeDolarApi _api = new();
    private readonly List<ServiceProvider> _providers = [];

    [Fact]
    public async Task GetCurrent_ReturnsTheSellRateAndReusesIt()
    {
        var service = CreateService(cacheMinutes: 10);

        var rate = await service.GetCurrent();
        await service.GetCurrent();

        Assert.Equal(1530.5m, rate.Rate);
        Assert.Equal(new DateTime(2026, 12, 23, 17, 0, 0, DateTimeKind.Utc), rate.Date);
        Assert.False(rate.IsStale);
        Assert.Equal(1, _api.Calls);
        Assert.Equal("https://dolarapi.com/v1/ambito/dolares/oficial", _api.LastUrl);
    }

    [Fact]
    public async Task BriefOutage_IsSolvedByRetrying()
    {
        _api.FailuresBeforeSuccess = 2;

        Assert.Equal(1530.5m, (await CreateService().GetCurrent()).Rate);
        Assert.Equal(3, _api.Calls);
    }

    [Fact]
    public async Task Outage_UsesTheLastRateAndOpensTheCircuit()
    {
        var service = CreateService();
        await service.GetCurrent();
        _api.Status = HttpStatusCode.InternalServerError;

        for (var i = 0; i < 3; i++)
        {
            var rate = await service.GetCurrent();
            Assert.Equal(1530.5m, rate.Rate);
            Assert.True(rate.IsStale);
        }

        // Con el circuito abierto ya no se llama a la API, aunque se siga pidiendo la cotización.
        var callsWithOpenCircuit = _api.Calls;
        Assert.True((await service.GetCurrent()).IsStale);
        Assert.Equal(callsWithOpenCircuit, _api.Calls);
        Assert.InRange(callsWithOpenCircuit, 5, 9);
    }

    [Theory]
    [InlineData(HttpStatusCode.ServiceUnavailable, ValidQuote)]
    [InlineData(HttpStatusCode.OK, """{ "venta": 0 }""")]
    [InlineData(HttpStatusCode.OK, "<html>Mantenimiento</html>")]
    public async Task WithoutAnyRate_ThrowsInsteadOfInventingOne(HttpStatusCode status, string body)
    {
        _api.Status = status;
        _api.Body = body;

        await Assert.ThrowsAsync<ExternalServiceException>(() => CreateService().GetCurrent());
    }

    // Con 0 minutos de caché, cada pedido consulta la API.
    private IExchangeRateService CreateService(int cacheMinutes = 0)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMemoryCache();
        services.Configure<DolarApiOptions>(options =>
        {
            options.CacheMinutes = cacheMinutes;
            options.RetryDelay = TimeSpan.FromMilliseconds(1);
        });
        services.AddHttpClient<IExchangeRateService, DolarApiClient>(
                client => client.BaseAddress = new Uri(new DolarApiOptions().BaseUrl))
            .ConfigurePrimaryHttpMessageHandler(() => _api)
            .AddDolarApiResilience();

        var provider = services.BuildServiceProvider();
        _providers.Add(provider);
        return provider.GetRequiredService<IExchangeRateService>();
    }

    public void Dispose() => _providers.ForEach(provider => provider.Dispose());

    private sealed class FakeDolarApi : HttpMessageHandler
    {
        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
        public string Body { get; set; } = ValidQuote;
        public int FailuresBeforeSuccess { get; set; }
        public int Calls { get; private set; }
        public string? LastUrl { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            LastUrl = request.RequestUri!.ToString();

            var status = Calls <= FailuresBeforeSuccess ? HttpStatusCode.BadGateway : Status;
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(Body, null, "application/json")
            });
        }
    }
}
