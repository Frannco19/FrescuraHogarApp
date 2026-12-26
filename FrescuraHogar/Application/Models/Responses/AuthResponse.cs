namespace Application.Models.Responses;

public class AuthResponse
{
    public required string Token { get; init; }
    public required DateTime Expira { get; init; }
    public required UsuarioResponse Usuario { get; init; }
}
