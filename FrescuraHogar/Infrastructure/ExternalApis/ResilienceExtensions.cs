using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;

namespace Infrastructure.ExternalApis;

public static class ResilienceExtensions
{
    /// <summary>Polly. El orden importa: cada estrategia envuelve a las siguientes.</summary>
    public static IHttpClientBuilder AddDolarApiResilience(this IHttpClientBuilder builder)
    {
        builder.AddResilienceHandler("dolar-api", (pipeline, context) =>
        {
            var options = context.ServiceProvider.GetRequiredService<IOptions<DolarApiOptions>>().Value;

            pipeline
                // 1. Retry: 3 reintentos, a 1, 2 y 4 segundos aproximadamente. Cubre cortes breves.
                .AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 3,
                    Delay = options.RetryDelay,
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true
                })
                // 2. Circuit breaker: si falla la mitad de al menos 5 intentos, corta 30 segundos.
                .AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                {
                    FailureRatio = 0.5,
                    MinimumThroughput = 5,
                    SamplingDuration = TimeSpan.FromSeconds(30),
                    BreakDuration = TimeSpan.FromSeconds(30)
                })
                // 3. Timeout de cada intento.
                .AddTimeout(TimeSpan.FromSeconds(5));
        });

        return builder;
    }
}
