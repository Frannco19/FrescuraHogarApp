using Microsoft.OpenApi;

namespace Web.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocs(this IServiceCollection services)
    {
        return services.AddSwaggerGen(options =>
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "FrescuraHogar API", Version = "v1" }));
    }

    /// <summary>Publica Swagger solo en desarrollo, para no exponer el mapa de la API en producción.</summary>
    public static WebApplication UseSwaggerDocs(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        return app;
    }
}
