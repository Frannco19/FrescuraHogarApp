using System.Diagnostics;

namespace Web.Middlewares;

/// <summary>Registra cada pedido con su resultado, su duración y el usuario que lo hizo.</summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startedAt = Stopwatch.GetTimestamp();

        try
        {
            await _next(context);
        }
        finally
        {
            // Se registra la ruta sin los parámetros, que pueden traer datos sensibles.
            _logger.LogInformation(
                "{Method} {Path} respondió {StatusCode} en {Duration:0} ms (usuario: {User})",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds,
                context.User.Identity?.Name ?? "anónimo");
        }
    }
}
