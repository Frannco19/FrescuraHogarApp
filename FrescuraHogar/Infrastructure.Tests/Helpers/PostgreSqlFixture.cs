using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Infrastructure.Tests.Helpers;

/// <summary>
/// Da a los tests una base PostgreSQL real, creada con las migraciones y borrada al final.
/// Usa Docker, o el servidor indicado en la variable de entorno FRESCURA_TEST_DB.
/// </summary>
public class PostgreSqlFixture : IAsyncLifetime
{
    private PostgreSqlContainer? _container;
    private string _connectionString = null!;

    public async Task InitializeAsync()
    {
        var server = Environment.GetEnvironmentVariable("FRESCURA_TEST_DB");

        if (string.IsNullOrWhiteSpace(server))
        {
            _container = new PostgreSqlBuilder("postgres:16-alpine").Build();
            await _container.StartAsync();
            server = _container.GetConnectionString();
        }

        // Siempre una base nueva con nombre único: nunca se toca una base existente.
        _connectionString = new NpgsqlConnectionStringBuilder(server)
        {
            Database = $"frescura_test_{Guid.NewGuid():N}"
        }.ConnectionString;

        await using var dbContext = CreateDbContext();
        await dbContext.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await using (var dbContext = CreateDbContext())
        {
            await dbContext.Database.EnsureDeletedAsync();
        }

        if (_container is not null)
            await _container.DisposeAsync();
    }

    public FrescuraHogarDbContext CreateDbContext()
    {
        return new FrescuraHogarDbContext(
            new DbContextOptionsBuilder<FrescuraHogarDbContext>().UseNpgsql(_connectionString).Options);
    }
}
