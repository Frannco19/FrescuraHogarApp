using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using Web.Extensions;

namespace Web.Controllers;

/// <summary>Cualquier usuario logueado, Admin o Employee, consulta y registra movimientos.</summary>
[ApiController]
[Route("api/[controller]")]
public class StockController : ControllerBase
{
    private readonly IStockService _stockService;

    public StockController(IStockService stockService)
    {
        _stockService = stockService;
    }

    /// <summary>Productos que llegaron a su stock mínimo y hay que reponer.</summary>
    [HttpGet("low")]
    public async Task<List<ProductResponse>> GetLowStock()
    {
        return await _stockService.GetLowStock();
    }

    [HttpGet("product/{productId:int}/movements")]
    public async Task<PagedResponse<StockMovementResponse>> GetMovements(
        int productId, [FromQuery] PageRequest request)
    {
        return await _stockService.GetMovements(productId, request);
    }

    /// <summary>Entra mercadería, por ejemplo una compra.</summary>
    [HttpPost("product/{productId:int}/entry")]
    public async Task<ActionResult<StockChangeResponse>> RegisterEntry(int productId, StockEntryRequest request)
    {
        var change = await _stockService.RegisterEntry(productId, request, User.GetUserId());
        return CreatedAtAction(nameof(GetMovements), new { productId }, change);
    }

    /// <summary>Sale mercadería, por ejemplo una venta. Nunca deja el stock negativo.</summary>
    [HttpPost("product/{productId:int}/exit")]
    public async Task<ActionResult<StockChangeResponse>> RegisterExit(int productId, StockExitRequest request)
    {
        var change = await _stockService.RegisterExit(productId, request, User.GetUserId());
        return CreatedAtAction(nameof(GetMovements), new { productId }, change);
    }

    /// <summary>Corrige el stock con lo que se contó en el estante. El motivo es obligatorio.</summary>
    [HttpPost("product/{productId:int}/adjustment")]
    public async Task<ActionResult<StockChangeResponse>> RegisterAdjustment(int productId, StockAdjustmentRequest request)
    {
        var change = await _stockService.RegisterAdjustment(productId, request, User.GetUserId());
        return CreatedAtAction(nameof(GetMovements), new { productId }, change);
    }
}
