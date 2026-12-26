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
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<IProductSupplierRepository, ProductSupplierRepository>();
        services.AddScoped<IPriceHistoryRepository, PriceHistoryRepository>();
        services.AddScoped<IStockMovementRepository, StockMovementRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddHealthChecks()
            .AddDbContextCheck<FrescuraHogarDbContext>("postgresql", tags: ["db"]);

        return services;
    }
}
