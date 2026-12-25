using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Web.Tests.Helpers;

/// <summary>Controller que solo existe en los tests, para provocar cada tipo de error.</summary>
[ApiController]
[Route("test/errores")]
public class ErroresController : ControllerBase
{
    [HttpGet("{tipo}")]
    public IActionResult Lanzar(string tipo) => throw (tipo switch
    {
        "validacion" => new ValidacionException("El nombre es obligatorio."),
        "no-encontrado" => new EntidadNoEncontradaException("Producto", 99),
        "stock" => new StockInsuficienteException("Lavandina 1L", 10, 11),
        "concurrencia" => new DbUpdateConcurrencyException("detalle interno de EF"),
        "externo" => new ServicioExternoException("DolarApi"),
        _ => new InvalidOperationException("clave-secreta-interna")
    });
}
