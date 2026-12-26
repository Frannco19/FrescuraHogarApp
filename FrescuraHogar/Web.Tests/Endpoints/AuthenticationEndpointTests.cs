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
    public async Task Login_AsInitialAdmin_ListsUsersWithoutExposingHash()
    {
        var admin = await _factory.CreateAdminClient();

        var response = await admin.GetAsync("/api/user");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains($"\"email\":\"{FrescuraHogarApiFactory.AdminEmail}\"", body);
        Assert.Contains("\"role\":\"Admin\"", body);
        Assert.DoesNotContain("hash", body, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(FrescuraHogarApiFactory.AdminEmail, "incorrecta")]
    [InlineData("noexiste@test.com", FrescuraHogarApiFactory.Password)]
    public async Task Login_WithInvalidCredentials_Returns401WithSameMessage(string email, string password)
    {
        var response = await _factory.CreateClient()
            .PostAsJsonAsync("/api/authentication/login", new { email, password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("Email o contrase", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Employee_OnAdminAction_Gets403()
    {
        await CreateEmployee("empleado403@test.com");
        var employee = await _factory.CreateClientFor("empleado403@test.com");

        var response = await employee.PostAsJsonAsync("/api/user", Employee("otro@test.com"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task WithoutToken_Gets401()
    {
        var response = await _factory.CreateClient().GetAsync("/api/user");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("otra-clave-que-no-es-la-de-la-api-1234567890", 60)] // Firmado por un tercero.
    [InlineData(FrescuraHogarApiFactory.JwtKey, -5)]              // Vencido.
    public async Task ForgedOrExpiredToken_Gets401(string key, int minutes)
    {
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "frescura-hogar-api",
            Audience = "frescura-hogar-web",
            NotBefore = DateTime.UtcNow.AddHours(-1),
            Expires = DateTime.UtcNow.AddMinutes(minutes),
            Subject = new ClaimsIdentity([new Claim("sub", "1"), new Claim("role", "Admin")]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256)
        });
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/user");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task DeactivatedUser_CannotLogInAgain()
    {
        var id = await CreateEmployee("baja@test.com");
        var admin = await _factory.CreateAdminClient();

        var deactivation = await admin.DeleteAsync($"/api/user/{id}");
        var login = await _factory.CreateClient().PostAsJsonAsync("/api/authentication/login",
            new { email = "baja@test.com", password = FrescuraHogarApiFactory.Password });

        Assert.Equal(HttpStatusCode.NoContent, deactivation.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task CreateUser_WithInvalidData_Returns400WithEveryError()
    {
        var admin = await _factory.CreateAdminClient();

        var response = await admin.PostAsJsonAsync("/api/user",
            new { username = "", email = "no-es-email", password = "corta" });
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = problem.RootElement.GetProperty("errors").EnumerateObject().Select(e => e.Name).Order();
        Assert.Equal(["Email", "Password", "Role", "Username"], errors);
    }

    [Fact]
    public async Task CreateUser_WithDuplicateEmail_Returns409()
    {
        await CreateEmployee("repetido@test.com");
        var admin = await _factory.CreateAdminClient();

        var response = await admin.PostAsJsonAsync("/api/user", Employee("repetido@test.com"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task MissingJwtKey_ApiDoesNotStartAndExplainsHowToFixIt()
    {
        await using var factory = _factory.WithWebHostBuilder(
            builder => builder.UseSetting("AuthenticationService:SecretForKey", "corta"));

        var error = Assert.Throws<OptionsValidationException>(() => factory.CreateClient());

        Assert.Contains("dotnet user-secrets set", error.Message);
    }

    private async Task<int> CreateEmployee(string email)
    {
        var admin = await _factory.CreateAdminClient();
        var response = await admin.PostAsJsonAsync("/api/user", Employee(email));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var user = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return user.RootElement.GetProperty("id").GetInt32();
    }

    private static object Employee(string email) =>
        new { username = "Ana", email, password = FrescuraHogarApiFactory.Password, role = "Employee" };
}
