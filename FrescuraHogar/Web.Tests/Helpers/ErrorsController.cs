using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Web.Tests.Helpers;

/// <summary>Controller que solo existe en los tests, para provocar cada tipo de error.</summary>
[ApiController]
[AllowAnonymous]
[Route("test/errors")]
public class ErrorsController : ControllerBase
{
    [HttpGet("{type}")]
    public IActionResult Throw(string type) => throw (type switch
    {
        "validation" => new DomainValidationException("El nombre es obligatorio."),
        "not-found" => new EntityNotFoundException("Producto", 99),
        "stock" => new InsufficientStockException("Lavandina 1L", 10, 11),
        "concurrency" => new DbUpdateConcurrencyException("detalle interno de EF"),
        "duplicate" => new DuplicateEntityException("Ya existe."),
        "unique-index" => new DbUpdateException("detalle interno de EF",
            new PostgresException("detalle interno", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation)),
        "external" => new ExternalServiceException("DolarApi"),
        _ => new InvalidOperationException("clave-secreta-interna")
    });
}
