using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Web.Tests.Helpers;

namespace Web.Tests.Endpoints;

public class AuthenticationEndpointTests : IClassFixture<FrescuraHogarApiFactory>
{
    private readonly FrescuraHogarApiFactory _factory;

    public AuthenticationEndpointTests(FrescuraHogarApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_DelAdminInicial_PermiteVerLosUsuariosSinExponerElHash()
    {
        var admin = await _factory.CrearClienteAdmin();

        var response = await admin.GetAsync("/api/usuario");
        var cuerpo = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains($"\"email\":\"{FrescuraHogarApiFactory.AdminEmail}\"", cuerpo);
        Assert.Contains("\"rol\":\"Admin\"", cuerpo);
        Assert.DoesNotContain("hash", cuerpo, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(FrescuraHogarApiFactory.AdminEmail, "incorrecta")]
    [InlineData("noexiste@test.com", FrescuraHogarApiFactory.Password)]
    public async Task Login_ConCredencialesInvalidas_Devuelve401ConElMismoMensaje(string email, string password)
    {
        var response = await _factory.CreateClient()
            .PostAsJsonAsync("/api/authentication/login", new { email, password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("Email o contrase", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Empleado_EnUnaAccionDeAdmin_Recibe403()
    {
        await CrearEmpleado("empleado403@test.com");
        var empleado = await _factory.CrearCliente("empleado403@test.com");

        var response = await empleado.PostAsJsonAsync("/api/usuario", Empleado("otro@test.com"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task SinToken_Recibe401()
    {
        var response = await _factory.CreateClient().GetAsync("/api/usuario");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("otra-clave-que-no-es-la-de-la-api-1234567890", 60)] // Firmado por un tercero.
    [InlineData(FrescuraHogarApiFactory.ClaveJwt, -5)]              // Vencido.
    public async Task TokenFalsificadoOVencido_Recibe401(string clave, int minutos)
    {
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "frescura-hogar-api",
            Audience = "frescura-hogar-web",
            NotBefore = DateTime.UtcNow.AddHours(-1),
            Expires = DateTime.UtcNow.AddMinutes(minutos),
            Subject = new ClaimsIdentity([new Claim("sub", "1"), new Claim("role", "Admin")]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)), SecurityAlgorithms.HmacSha256)
        });
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/usuario");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UsuarioDesactivado_NoPuedeVolverAEntrar()
    {
        var id = await CrearEmpleado("baja@test.com");
        var admin = await _factory.CrearClienteAdmin();

        var baja = await admin.DeleteAsync($"/api/usuario/{id}");
        var login = await _factory.CreateClient().PostAsJsonAsync("/api/authentication/login",
            new { email = "baja@test.com", password = FrescuraHogarApiFactory.Password });

        Assert.Equal(HttpStatusCode.NoContent, baja.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task CrearUsuario_ConDatosInvalidos_Devuelve400ConCadaError()
    {
        var admin = await _factory.CrearClienteAdmin();

        var response = await admin.PostAsJsonAsync("/api/usuario",
            new { nombreUsuario = "", email = "no-es-email", password = "corta" });
        using var problema = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errores = problema.RootElement.GetProperty("errors").EnumerateObject().Select(e => e.Name).Order();
        Assert.Equal(["Email", "NombreUsuario", "Password", "Rol"], errores);
    }

    [Fact]
    public async Task CrearUsuario_ConEmailRepetido_Devuelve409()
    {
        await CrearEmpleado("repetido@test.com");
        var admin = await _factory.CrearClienteAdmin();

        var response = await admin.PostAsJsonAsync("/api/usuario", Empleado("repetido@test.com"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task SinClaveJwt_LaApiNoArrancaYExplicaComoConfigurarla()
    {
        await using var factory = _factory.WithWebHostBuilder(
            builder => builder.UseSetting("AuthenticationService:SecretForKey", "corta"));

        var error = Assert.Throws<OptionsValidationException>(() => factory.CreateClient());

        Assert.Contains("dotnet user-secrets set", error.Message);
    }

    private async Task<int> CrearEmpleado(string email)
    {
        var admin = await _factory.CrearClienteAdmin();
        var response = await admin.PostAsJsonAsync("/api/usuario", Empleado(email));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var usuario = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return usuario.RootElement.GetProperty("id").GetInt32();
    }

    private static object Empleado(string email) =>
        new { nombreUsuario = "Ana", email, password = FrescuraHogarApiFactory.Password, rol = "Empleado" };
}
