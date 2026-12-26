using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.Interfaces;
using Application.Tests.Fakes;
using Domain.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Web.Tests.Helpers;

/// <summary>
/// Levanta la API en memoria, con repositorios en memoria en lugar de PostgreSQL.
/// Suma ErrorsController y guarda los logs para revisarlos.
/// </summary>
public class FrescuraHogarApiFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@test.com";
    public const string Password = "Password1!";
    public const string JwtKey = "clave-solo-para-tests-de-mas-de-32-caracteres";

    public ConcurrentQueue<string> Logs { get; } = new();

    public Task<HttpClient> CreateAdminClient() => CreateClientFor(AdminEmail);

    /// <summary>Hace login y devuelve un cliente que envía el token en cada pedido.</summary>
    public async Task<HttpClient> CreateClientFor(string email)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/authentication/login", new { email, password = Password });
        response.EnsureSuccessStatusCode();

        var token = (await response.Content.ReadFromJsonAsync<TestLogin>())!.Token;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private record TestLogin(string Token);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureLogging(logging => logging.AddProvider(new InMemoryLogger(Logs)));
        builder.UseSetting("AuthenticationService:SecretForKey", JwtKey);
        builder.UseSetting("InitialAdmin:Email", AdminEmail);
        builder.UseSetting("InitialAdmin:Password", Password);

        builder.ConfigureTestServices(services =>
        {
            services.AddControllers().AddApplicationPart(typeof(ErrorsController).Assembly);

            var users = new FakeUserRepository();
            var suppliers = new FakeSupplierRepository();
            var categories = new FakeCategoryRepository();
            var products = new FakeProductRepository(categories);
            services.AddSingleton<IExchangeRateService>(new FakeExchangeRateService());
            services.AddSingleton<IUnitOfWork>(new FakeUnitOfWork());
            services.AddSingleton<IUserRepository>(users);
            services.AddSingleton<ISupplierRepository>(suppliers);
            services.AddSingleton<ICategoryRepository>(categories);
            services.AddSingleton<IProductRepository>(products);
            services.AddSingleton<IProductSupplierRepository>(new FakeProductSupplierRepository(products, suppliers));
            services.AddSingleton<IPriceHistoryRepository>(new FakePriceHistoryRepository(users));
            services.AddSingleton<IStockMovementRepository>(new FakeStockMovementRepository(users, suppliers));
        });
    }

    private sealed class InMemoryLogger(ConcurrentQueue<string> logs) : ILoggerProvider, ILogger
    {
        public ILogger CreateLogger(string categoryName) => this;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            logs.Enqueue($"{logLevel}: {formatter(state, exception)} {exception}");

        public void Dispose()
        {
        }
    }
}
