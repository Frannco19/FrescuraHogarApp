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
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(1);

    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AuthenticationServiceOptions _options;

    public AuthenticationService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IOptions<AuthenticationServiceOptions> options)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _options = options.Value;
    }

    public async Task<AuthResponse?> Login(LoginRequest request)
    {
        var user = await _userRepository.GetByEmail(request.Email);

        // Si el email no existe se compara igual contra un hash falso. Así la respuesta
        // tarda lo mismo y nadie puede averiguar qué emails están registrados.
        var hash = user?.PasswordHash ?? BCryptPasswordHasher.FakeHash;
        var passwordMatches = _passwordHasher.Verify(request.Password, hash);

        if (user is null || !passwordMatches || !user.IsActive)
            return null;

        var expiresAt = DateTime.UtcNow.Add(TokenLifetime);
        return new AuthResponse
        {
            Token = CreateToken(user, expiresAt),
            ExpiresAt = expiresAt,
            User = UserResponse.From(user)
        };
    }

    private string CreateToken(User user, DateTime expiresAt)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretForKey));

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", user.Id.ToString()),
                new Claim("name", user.Username),
                new Claim("role", user.Role.ToString())
            ])
        });
    }
}
