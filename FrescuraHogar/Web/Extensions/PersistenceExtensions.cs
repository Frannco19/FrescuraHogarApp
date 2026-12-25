using Domain.Interfaces;
using Infrastructure;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace Web.Extensions;

public static class PersistenceExtensions
{
    /// <summary>Registra el DbContext, los repositorios y el chequeo de la base de datos.</summary>
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FrescuraHogarDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("FrescuraHogar")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IProductoRepository, ProductoRepository>();
        services.AddScoped<IProveedorRepository, ProveedorRepository>();
        services.AddScoped<IProductoProveedorRepository, ProductoProveedorRepository>();
        services.AddScoped<IHistorialPrecioRepository, HistorialPrecioRepository>();
        services.AddScoped<IMovimientoStockRepository, MovimientoStockRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();

        services.AddHealthChecks()
            .AddDbContextCheck<FrescuraHogarDbContext>("postgresql", tags: ["db"]);

        return services;
    }
}
