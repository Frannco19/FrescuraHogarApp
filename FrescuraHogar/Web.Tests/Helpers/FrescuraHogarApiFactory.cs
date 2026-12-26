using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.Tests.Fakes;
using Domain.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Web.Tests.Helpers;

/// <summary>
/// Levanta la API en memoria, con usuarios en memoria en lugar de PostgreSQL.
/// Suma ErroresController y guarda los logs para revisarlos.
/// </summary>
public class FrescuraHogarApiFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@test.com";
    public const string Password = "Password1!";
    public const string ClaveJwt = "clave-solo-para-tests-de-mas-de-32-caracteres";

    public ConcurrentQueue<string> Logs { get; } = new();

    public Task<HttpClient> CrearClienteAdmin() => CrearCliente(AdminEmail);

    /// <summary>Hace login y devuelve un cliente que envía el token en cada pedido.</summary>
    public async Task<HttpClient> CrearCliente(string email)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/authentication/login", new { email, password = Password });
        response.EnsureSuccessStatusCode();

        var token = (await response.Content.ReadFromJsonAsync<LoginDePrueba>())!.Token;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private record LoginDePrueba(string Token);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureLogging(logging => logging.AddProvider(new LogEnMemoria(Logs)));
        builder.UseSetting("AuthenticationService:SecretForKey", ClaveJwt);
        builder.UseSetting("AdminInicial:Email", AdminEmail);
        builder.UseSetting("AdminInicial:Password", Password);

        builder.ConfigureTestServices(services =>
        {
            services.AddControllers().AddApplicationPart(typeof(ErroresController).Assembly);

            var usuarios = new FakeUsuarioRepository();
            services.AddSingleton<IUsuarioRepository>(usuarios);
            services.AddSingleton<IUnitOfWork>(usuarios);
        });
    }

    private sealed class LogEnMemoria(ConcurrentQueue<string> logs) : ILoggerProvider, ILogger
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
