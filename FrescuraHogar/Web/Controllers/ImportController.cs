using System.ComponentModel.DataAnnotations;
using Application.Interfaces;
using Application.Models.Responses;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Extensions;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(Role.Admin))]
public class ImportController : ControllerBase
{
    private const long MaxFileSize = 5 * 1024 * 1024;

    private readonly IImportService _importService;

    public ImportController(IImportService importService)
    {
        _importService = importService;
    }

    /// <summary>
    /// Importa la lista de precios de un proveedor (.xlsx o .csv). Con confirm en false solo
    /// muestra qué cambiaría. Con confirm en true aplica todo, o responde 422 y no aplica nada
    /// si alguna fila tiene un error.
    /// </summary>
    [HttpPost("prices")]
    [ProducesResponseType<ImportResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ImportResponse>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ImportResponse>> ImportPrices(
        [Required(ErrorMessage = "Elegí un archivo.")] IFormFile? file,
        [FromQuery, Range(1, int.MaxValue, ErrorMessage = "Elegí un proveedor.")] int supplierId,
        [FromQuery] bool confirm = false)
    {
        if (file!.Length > MaxFileSize)
            throw new DomainValidationException("El archivo supera los 5 MB.");

        await using var stream = file.OpenReadStream();
        var result = await _importService.ImportPrices(
            supplierId, file.FileName, stream, confirm, User.GetUserId());

        return confirm && !result.Applied ? UnprocessableEntity(result) : result;
    }
}
