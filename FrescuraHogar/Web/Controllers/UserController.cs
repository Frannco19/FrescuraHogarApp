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
[Authorize(Roles = nameof(Role.Admin))]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<List<UserResponse>> GetAll()
    {
        return await _userService.GetAll();
    }

    [HttpGet("{id:int}")]
    public async Task<UserResponse> Get(int id)
    {
        return await _userService.Get(id);
    }

    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create(CreateUserRequest request)
    {
        var user = await _userService.Create(request);
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }

    [HttpPut("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        await _userService.Activate(id);
        return NoContent();
    }

    /// <summary>Baja lógica: el usuario no puede volver a entrar, pero su historial se conserva.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _userService.Deactivate(id, User.GetUserId());
        return NoContent();
    }
}
