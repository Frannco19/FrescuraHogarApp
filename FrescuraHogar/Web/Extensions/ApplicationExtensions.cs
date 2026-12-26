using Application.Interfaces;
using Application.Services;
using Application.Strategies;

namespace Web.Extensions;

public static class ApplicationExtensions
{
    /// <summary>Registra los servicios con los casos de uso del negocio.</summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IPriceService, PriceService>();
        services.AddScoped<IStockService, StockService>();

        // PriceService las recibe todas juntas y usa la que eligió cada producto.
        services.AddSingleton<IPricingStrategy, ManualPriceStrategy>();
        services.AddSingleton<IPricingStrategy, PercentageMarginStrategy>();
        services.AddSingleton<IPricingStrategy, FixedAmountStrategy>();

        return services;
    }
}
