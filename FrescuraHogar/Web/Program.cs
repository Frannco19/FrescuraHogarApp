using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Web.Extensions;
using Web.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// 1. Servicios
builder.Services.AddControllers();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddSwaggerDocs();

var app = builder.Build();

// 2. Pipeline HTTP. El orden importa: cada middleware envuelve a los siguientes.
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwaggerDocs();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();

// 3. Endpoints
app.MapControllers();

// /health indica si la API está viva. /health/db indica si además llega a PostgreSQL.
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = check => !check.Tags.Contains("db") });
app.MapHealthChecks("/health/db", new HealthCheckOptions { Predicate = check => check.Tags.Contains("db") });

app.Run();
