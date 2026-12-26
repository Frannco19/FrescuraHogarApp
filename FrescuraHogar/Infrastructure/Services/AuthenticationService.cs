using System.Security.Claims;
using System.Text;
using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public class AuthenticationService : ICustomAuthenticationService
{
    private static readonly TimeSpan DuracionToken = TimeSpan.FromHours(1);

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AuthenticationServiceOptions _options;

    public AuthenticationService(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        IOptions<AuthenticationServiceOptions> options)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _options = options.Value;
    }

    public async Task<AuthResponse?> Login(LoginRequest request)
    {
        var usuario = await _usuarioRepository.GetByEmail(request.Email);

        // Si el email no existe se compara igual contra un hash falso. Así la respuesta
        // tarda lo mismo y nadie puede averiguar qué emails están registrados.
        var hash = usuario?.PasswordHash ?? BCryptPasswordHasher.HashFalso;
        var passwordCorrecta = _passwordHasher.Verificar(request.Password, hash);

        if (usuario is null || !passwordCorrecta || !usuario.Activo)
            return null;

        var expira = DateTime.UtcNow.Add(DuracionToken);
        return new AuthResponse
        {
            Token = CrearToken(usuario, expira),
            Expira = expira,
            Usuario = UsuarioResponse.Desde(usuario)
        };
    }

    private string CrearToken(Usuario usuario, DateTime expira)
    {
        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretForKey));

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Expires = expira,
            SigningCredentials = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256),
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", usuario.Id.ToString()),
                new Claim("name", usuario.NombreUsuario),
                new Claim("role", usuario.Rol.ToString())
            ])
        });
    }
}
