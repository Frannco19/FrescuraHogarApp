using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Web.Tests.Helpers;

namespace Web.Tests.Middlewares;

public class PipelineTests : IClassFixture<FrescuraHogarApiFactory>
{
    private const string Frontend = "http://localhost:5173";

    private readonly FrescuraHogarApiFactory _factory;

    public PipelineTests(FrescuraHogarApiFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("validation", 400, "El nombre es obligatorio.")]
    [InlineData("not-found", 404, "No se encontró Producto con identificador 99.")]
    [InlineData("stock", 409, "Stock insuficiente de Lavandina 1L: hay 10 y se pidieron 11.")]
    [InlineData("concurrency", 409, "Otro usuario modificó este registro. Volvé a cargarlo e intentá de nuevo.")]
    [InlineData("duplicate", 409, "Ya existe.")]
    [InlineData("unique-index", 409, "Ya existe un registro con esos datos.")]
    [InlineData("external", 503, "El servicio DolarApi no está disponible.")]
    public async Task ExpectedError_ReturnsProblemDetails(string type, int statusCode, string detail)
    {
        var response = await _factory.CreateClient().GetAsync($"/test/errors/{type}");
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(statusCode, (int)response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(statusCode, problem.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(detail, problem.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task UnexpectedError_HidesDetailAndLogsIt()
    {
        var response = await _factory.CreateClient().GetAsync("/test/errors/unexpected");
        var body = await response.Content.ReadAsStringAsync();
        using var problem = JsonDocument.Parse(body);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.DoesNotContain("clave-secreta-interna", body);
        Assert.DoesNotContain("ErrorsController", body);

        // El traceId de la respuesta permite encontrar el error completo en el log.
        var traceId = problem.RootElement.GetProperty("traceId").GetString()!;
        Assert.Contains(_factory.Logs, log => log.Contains(traceId) && log.Contains("clave-secreta-interna"));
    }

    [Fact]
    public async Task RequestLogging_LogsFinalStatusWithoutQueryString()
    {
        await _factory.CreateClient().GetAsync("/test/errors/logging?token=no-registrar");

        // El servidor escribe el log justo después de responder: se espera hasta un segundo.
        const string expected = "GET /test/errors/logging respondió 500 en";
        for (var i = 0; i < 20 && !_factory.Logs.Any(log => log.Contains(expected)); i++)
            await Task.Delay(50);

        var line = Assert.Single(_factory.Logs, log => log.Contains(expected));
        Assert.Contains("usuario: anónimo", line);
        Assert.DoesNotContain("no-registrar", line);
    }

    [Theory]
    [InlineData("/health")]
    [InlineData("/test/errors/stock")]
    public async Task Cors_AllowsFrontendToReadResponsesAndErrors(string path)
    {
        var response = await SendFrom(Frontend, path);

        Assert.Equal(Frontend, Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
    }

    [Fact]
    public async Task Cors_RejectsOtherSites()
    {
        var response = await SendFrom("https://otro-sitio.com", "/health");

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Theory]
    [InlineData("Development", HttpStatusCode.OK)]
    [InlineData("Production", HttpStatusCode.NotFound)]
    public async Task Swagger_OnlyExistsInDevelopment(string environment, HttpStatusCode expected)
    {
        await using var factory = _factory.WithWebHostBuilder(builder => builder.UseEnvironment(environment));

        // Se envía un token porque, sin él, una ruta inexistente responde 401 en vez de 404.
        var admin = await _factory.CreateAdminClient();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = admin.DefaultRequestHeaders.Authorization;

        var response = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(expected, response.StatusCode);
    }

    private async Task<HttpResponseMessage> SendFrom(string origin, string path)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("Origin", origin);
        return await _factory.CreateClient().SendAsync(request);
    }
}
