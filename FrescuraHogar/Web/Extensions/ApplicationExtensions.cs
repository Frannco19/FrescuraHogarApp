using Application.Interfaces;
using Application.Services;

namespace Web.Extensions;

public static class ApplicationExtensions
{
    /// <summary>Registra los servicios con los casos de uso del negocio.</summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUsuarioService, UsuarioService>();

        return services;
    }
}
