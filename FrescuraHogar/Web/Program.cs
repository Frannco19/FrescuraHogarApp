using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

// 1. Servicios
builder.Services.AddControllers();
builder.Services.AddPersistence(builder.Configuration);

var app = builder.Build();

// 2. Pipeline HTTP
app.UseHttpsRedirection();
app.UseAuthorization();

// 3. Endpoints
app.MapControllers();

// /health indica si la API está viva. /health/db indica si además llega a PostgreSQL.
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = check => !check.Tags.Contains("db") });
app.MapHealthChecks("/health/db", new HealthCheckOptions { Predicate = check => check.Tags.Contains("db") });

app.Run();
