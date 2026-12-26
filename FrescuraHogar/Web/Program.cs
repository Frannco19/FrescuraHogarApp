using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Web.Extensions;
using Web.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// 1. Servicios
builder.Services.AddControllers().AddJsonOptions(options =>
    // Los enums viajan como texto ("Admin") y no como número (1).
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddProblemDetails();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddExternalApis(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddSwaggerDocs();

var app = builder.Build();

await app.CreateInitialAdmin();

// 2. Pipeline HTTP. El orden importa: cada middleware envuelve a los siguientes.
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseStatusCodePages(); // Completa los 401, 403 y 404 vacíos con ProblemDetails.
app.UseSwaggerDocs();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication(); // ¿Quién sos? Valida el token.
app.UseAuthorization();  // ¿Podés hacer esto? Controla el rol.

// 3. Endpoints
app.MapControllers();

// /health indica si la API está viva. /health/db indica si además llega a PostgreSQL.
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = check => !check.Tags.Contains("db") })
    .AllowAnonymous();
app.MapHealthChecks("/health/db", new HealthCheckOptions { Predicate = check => check.Tags.Contains("db") })
    .AllowAnonymous();

app.Run();
