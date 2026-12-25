namespace Web.Extensions;

public static class CorsExtensions
{
    /// <summary>Permite que solo el frontend llame a la API desde un navegador.</summary>
    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        // Si no hay orígenes configurados, no se permite ninguno.
        var origenes = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        return services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(origenes)
            .AllowAnyHeader()
            .AllowAnyMethod()));
    }
}
