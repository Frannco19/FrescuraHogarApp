using System.Security.Claims;
using System.Text;
using Application.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Web.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<AuthenticationServiceOptions>()
            .Bind(configuration.GetSection(AuthenticationServiceOptions.Seccion))
            .Validate(options => options.TieneClaveValida,
                "Falta la clave JWT, o tiene menos de 32 caracteres. Guardala con: " +
                "dotnet user-secrets set \"AuthenticationService:SecretForKey\" \"TU_CLAVE\" --project Web")
            .ValidateOnStart();
        services.Configure<AdminInicialOptions>(configuration.GetSection(AdminInicialOptions.Seccion));

        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<ICustomAuthenticationService, AuthenticationService>();
        services.AddScoped<AdminSeeder>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<AuthenticationServiceOptions>>((jwt, authOptions) =>
            {
                var options = authOptions.Value;

                // Conserva los nombres cortos del token: sub, name y role.
                jwt.MapInboundClaims = false;
                jwt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = options.Issuer,
                    ValidAudience = options.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SecretForKey)),
                    ValidateIssuerSigningKey = true,
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = "name",
                    RoleClaimType = "role"
                };
            });

        // Todo endpoint pide un usuario logueado, salvo los marcados con AllowAnonymous.
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }

    public static async Task CrearAdminInicial(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AdminSeeder>().CrearSiHaceFalta();
    }

    /// <summary>Id del usuario logueado, tomado del token.</summary>
    public static int GetUsuarioId(this ClaimsPrincipal user)
    {
        return int.Parse(user.FindFirstValue("sub")!);
    }
}
