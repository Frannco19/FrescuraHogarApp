using System.Diagnostics;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Web.Middlewares;

/// <summary>Convierte cualquier excepción en una respuesta ProblemDetails, sin detalles internos.</summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // Visual Studio no se detiene en los errores que este método convierte en respuesta.
    [DebuggerDisableUserUnhandledExceptions]
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // El cliente cerró la conexión: no es un error ni hay a quién responderle.
            context.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
        }
        // Si la respuesta ya empezó a enviarse, no se puede reemplazar por otra.
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            await WriteError(context, exception);
        }
    }

    private async Task WriteError(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = Translate(exception);
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Error {StatusCode} (traceId: {TraceId})", statusCode, traceId);

            // Un error inesperado sí conviene verlo en el depurador. Sin depurador no hace nada.
            Debugger.BreakForUserUnhandledException(exception);
        }
        else
            _logger.LogWarning("Pedido rechazado con {StatusCode}: {Message}", statusCode, exception.Message);

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };
        problem.Extensions["traceId"] = traceId;

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
    }

    private static (int StatusCode, string Title, string Detail) Translate(Exception exception) => exception switch
    {
        DomainValidationException =>
            (StatusCodes.Status400BadRequest, "Datos inválidos", exception.Message),

        EntityNotFoundException =>
            (StatusCodes.Status404NotFound, "No encontrado", exception.Message),

        InsufficientStockException =>
            (StatusCodes.Status409Conflict, "Stock insuficiente", exception.Message),

        DuplicateEntityException =>
            (StatusCodes.Status409Conflict, "Dato duplicado", exception.Message),

        // Dos pedidos simultáneos con el mismo dato: lo frena el índice único de la base.
        DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } } =>
            (StatusCodes.Status409Conflict, "Dato duplicado", "Ya existe un registro con esos datos."),

        DbUpdateConcurrencyException =>
            (StatusCodes.Status409Conflict, "Conflicto de edición",
                "Otro usuario modificó este registro. Volvé a cargarlo e intentá de nuevo."),

        ExternalServiceException =>
            (StatusCodes.Status503ServiceUnavailable, "Servicio externo no disponible", exception.Message),

        _ =>
            (StatusCodes.Status500InternalServerError, "Error interno",
                "Ocurrió un error inesperado. Si se repite, informá el traceId.")
    };
}
