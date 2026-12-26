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
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<PagedResponse<ProductResponse>> Search([FromQuery] ProductSearchRequest request)
    {
        return await _productService.Search(request);
    }

    [HttpGet("{id:int}")]
    public async Task<ProductResponse> Get(int id)
    {
        return await _productService.Get(id);
    }

    [HttpPost]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<ActionResult<ProductResponse>> Create(ProductRequest request)
    {
        var product = await _productService.Create(request);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<ProductResponse> Update(int id, ProductRequest request)
    {
        return await _productService.Update(id, request);
    }

    [HttpPut("{id:int}/activate")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<IActionResult> Activate(int id)
    {
        await _productService.Activate(id);
        return NoContent();
    }

    /// <summary>Baja lógica: el producto deja de aparecer, pero su historial se conserva.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _productService.Deactivate(id);
        return NoContent();
    }
}
