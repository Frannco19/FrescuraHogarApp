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
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<List<CategoryResponse>> GetAll(bool includeInactive = false)
    {
        return await _categoryService.GetAll(includeInactive);
    }

    [HttpGet("{id:int}")]
    public async Task<CategoryResponse> Get(int id)
    {
        return await _categoryService.Get(id);
    }

    [HttpPost]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<ActionResult<CategoryResponse>> Create(CategoryRequest request)
    {
        var category = await _categoryService.Create(request);
        return CreatedAtAction(nameof(Get), new { id = category.Id }, category);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<CategoryResponse> Update(int id, CategoryRequest request)
    {
        return await _categoryService.Update(id, request);
    }

    [HttpPut("{id:int}/activate")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<IActionResult> Activate(int id)
    {
        await _categoryService.Activate(id);
        return NoContent();
    }

    /// <summary>Baja lógica: la categoría deja de aparecer, pero no se borra.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _categoryService.Deactivate(id);
        return NoContent();
    }
}
