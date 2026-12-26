using Application.Models.Requests;
using Application.Models.Responses;

namespace Application.Interfaces;

public interface ICustomAuthenticationService
{
    /// <returns>El token y los datos del usuario, o null si las credenciales no son válidas.</returns>
    Task<AuthResponse?> Login(LoginRequest request);
}
