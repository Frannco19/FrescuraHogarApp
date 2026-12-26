using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Extensions;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(Rol.Admin))]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuarioController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<List<UsuarioResponse>> GetAll()
    {
        return await _usuarioService.GetAll();
    }

    [HttpGet("{id:int}")]
    public async Task<UsuarioResponse> Get(int id)
    {
        return await _usuarioService.Get(id);
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioResponse>> Crear(CrearUsuarioRequest request)
    {
        var usuario = await _usuarioService.Crear(request);
        return CreatedAtAction(nameof(Get), new { id = usuario.Id }, usuario);
    }

    [HttpPut("{id:int}/activar")]
    public async Task<IActionResult> Activar(int id)
    {
        await _usuarioService.Activar(id);
        return NoContent();
    }

    /// <summary>Baja lógica: el usuario no puede volver a entrar, pero su historial se conserva.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id)
    {
        await _usuarioService.Desactivar(id, User.GetUsuarioId());
        return NoContent();
    }
}
