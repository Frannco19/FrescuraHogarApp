using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Extensions;

namespace Web.Controllers;

/// <summary>Cualquier usuario logueado puede consultar. Solo un Admin puede cambiar precios.</summary>
[ApiController]
[Route("api/[controller]/product/{productId:int}")]
public class PriceController : ControllerBase
{
    private readonly IPriceService _priceService;

    public PriceController(IPriceService priceService)
    {
        _priceService = priceService;
    }

    /// <summary>Precio de venta y costos por proveedor, del más barato al más caro.</summary>
    [HttpGet]
    public async Task<ProductPricesResponse> GetPrices(int productId)
    {
        return await _priceService.GetPrices(productId);
    }

    [HttpGet("history")]
    public async Task<List<PriceHistoryResponse>> GetHistory(int productId)
    {
        return await _priceService.GetHistory(productId);
    }

    /// <summary>Define el precio de venta: a mano, o calculado sobre el costo del proveedor preferido.</summary>
    [HttpPut("sale")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<ProductPricesResponse> SetSalePrice(int productId, SalePriceRequest request)
    {
        return await _priceService.SetSalePrice(productId, request, User.GetUserId());
    }

    /// <summary>Agrega un proveedor al producto o actualiza su costo.</summary>
    [HttpPut("supplier/{supplierId:int}")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<ProductPricesResponse> SetSupplierCost(
        int productId, int supplierId, SupplierCostRequest request)
    {
        return await _priceService.SetSupplierCost(productId, supplierId, request, User.GetUserId());
    }

    /// <summary>El costo del proveedor preferido es la base del precio de venta.</summary>
    [HttpPut("supplier/{supplierId:int}/preferred")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<ProductPricesResponse> SetPreferredSupplier(int productId, int supplierId)
    {
        return await _priceService.SetPreferredSupplier(productId, supplierId, User.GetUserId());
    }

    /// <summary>Aplica la cotización de hoy a los precios calculados sobre un costo en dólares.</summary>
    [HttpPost("/api/price/recalculate")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<PriceRecalculationResponse> RecalculateDollarPrices()
    {
        return await _priceService.RecalculateDollarPrices(User.GetUserId());
    }

    /// <summary>Quita el proveedor del producto. Su historial de costos se conserva.</summary>
    [HttpDelete("supplier/{supplierId:int}")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<ProductPricesResponse> RemoveSupplier(int productId, int supplierId)
    {
        return await _priceService.RemoveSupplier(productId, supplierId);
    }
}
