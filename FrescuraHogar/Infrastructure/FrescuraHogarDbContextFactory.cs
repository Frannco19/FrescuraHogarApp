using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastructure;

/// <summary>
/// Crea el DbContext cuando se usan los comandos "dotnet ef", sin levantar la API.
/// Lee la conexión de User Secrets o de la variable de entorno ConnectionStrings__FrescuraHogar.
/// </summary>
public class FrescuraHogarDbContextFactory : IDesignTimeDbContextFactory<FrescuraHogarDbContext>
{
    // El mismo valor que UserSecretsId en Web.csproj.
    private const string UserSecretsId = "frescura-hogar-api";

    public FrescuraHogarDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(UserSecretsId)
            .AddEnvironmentVariables()
            .Build();

        // Crear una migración no necesita conexión. Aplicarla, sí.
        var options = new DbContextOptionsBuilder<FrescuraHogarDbContext>()
            .UseNpgsql(configuration.GetConnectionString("FrescuraHogar"))
            .Options;

        return new FrescuraHogarDbContext(options);
    }
}
