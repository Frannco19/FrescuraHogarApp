using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

/// <summary>Cualquier usuario logueado puede consultar. Solo un Admin puede modificar.</summary>
[ApiController]
[Route("api/[controller]")]
public class SupplierController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SupplierController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [HttpGet]
    public async Task<List<SupplierResponse>> GetAll(bool includeInactive = false)
    {
        return await _supplierService.GetAll(includeInactive);
    }

    [HttpGet("{id:int}")]
    public async Task<SupplierResponse> Get(int id)
    {
        return await _supplierService.Get(id);
    }

    [HttpPost]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<ActionResult<SupplierResponse>> Create(SupplierRequest request)
    {
        var supplier = await _supplierService.Create(request);
        return CreatedAtAction(nameof(Get), new { id = supplier.Id }, supplier);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<SupplierResponse> Update(int id, SupplierRequest request)
    {
        return await _supplierService.Update(id, request);
    }

    [HttpPut("{id:int}/activate")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<IActionResult> Activate(int id)
    {
        await _supplierService.Activate(id);
        return NoContent();
    }

    /// <summary>Baja lógica: el proveedor deja de aparecer, pero sus costos y movimientos se conservan.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _supplierService.Deactivate(id);
        return NoContent();
    }
}
