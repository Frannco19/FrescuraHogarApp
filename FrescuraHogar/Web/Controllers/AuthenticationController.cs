using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly ICustomAuthenticationService _authenticationService;

    public AuthenticationController(ICustomAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var respuesta = await _authenticationService.Login(request);

        // El mensaje no aclara qué dato falló, para no dar pistas.
        if (respuesta is null)
            return Problem(statusCode: 401, title: "No autorizado", detail: "Email o contraseña incorrectos.");

        return respuesta;
    }
}
