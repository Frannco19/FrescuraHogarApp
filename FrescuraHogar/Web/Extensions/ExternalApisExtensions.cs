using Application.Interfaces;
using Infrastructure.ExternalApis;
using Microsoft.Extensions.Options;

namespace Web.Extensions;

public static class ExternalApisExtensions
{
    /// <summary>Registra los clientes de servicios de terceros.</summary>
    public static IServiceCollection AddExternalApis(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DolarApiOptions>(configuration.GetSection(DolarApiOptions.SectionName));
        services.AddMemoryCache();

        // IHttpClientFactory crea el HttpClient y reutiliza las conexiones.
        services.AddHttpClient<IExchangeRateService, DolarApiClient>((provider, client) =>
                client.BaseAddress = new Uri(provider.GetRequiredService<IOptions<DolarApiOptions>>().Value.BaseUrl))
            .AddDolarApiResilience();

        return services;
    }
}
