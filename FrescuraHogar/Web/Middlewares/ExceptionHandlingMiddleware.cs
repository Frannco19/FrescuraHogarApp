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
            await ResponderError(context, exception);
        }
    }

    private async Task ResponderError(HttpContext context, Exception exception)
    {
        var (codigo, titulo, detalle) = Traducir(exception);
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

        if (codigo >= StatusCodes.Status500InternalServerError)
            _logger.LogError(exception, "Error {Codigo} (traceId: {TraceId})", codigo, traceId);
        else
            _logger.LogWarning("Pedido rechazado con {Codigo}: {Mensaje}", codigo, exception.Message);

        var problema = new ProblemDetails
        {
            Status = codigo,
            Title = titulo,
            Detail = detalle,
            Instance = context.Request.Path
        };
        problema.Extensions["traceId"] = traceId;

        context.Response.Clear();
        context.Response.StatusCode = codigo;
        await context.Response.WriteAsJsonAsync(problema, options: null, contentType: "application/problem+json");
    }

    private static (int Codigo, string Titulo, string Detalle) Traducir(Exception exception) => exception switch
    {
        ValidacionException =>
            (StatusCodes.Status400BadRequest, "Datos inválidos", exception.Message),

        EntidadNoEncontradaException =>
            (StatusCodes.Status404NotFound, "No encontrado", exception.Message),

        StockInsuficienteException =>
            (StatusCodes.Status409Conflict, "Stock insuficiente", exception.Message),

        EntidadDuplicadaException =>
            (StatusCodes.Status409Conflict, "Dato duplicado", exception.Message),

        // Dos pedidos simultáneos con el mismo dato: lo frena el índice único de la base.
        DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } } =>
            (StatusCodes.Status409Conflict, "Dato duplicado", "Ya existe un registro con esos datos."),

        DbUpdateConcurrencyException =>
            (StatusCodes.Status409Conflict, "Conflicto de edición",
                "Otro usuario modificó este registro. Volvé a cargarlo e intentá de nuevo."),

        ServicioExternoException =>
            (StatusCodes.Status503ServiceUnavailable, "Servicio externo no disponible", exception.Message),

        _ =>
            (StatusCodes.Status500InternalServerError, "Error interno",
                "Ocurrió un error inesperado. Si se repite, informá el traceId.")
    };
}
