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
    [InlineData("validacion", 400, "El nombre es obligatorio.")]
    [InlineData("no-encontrado", 404, "No se encontró Producto con identificador 99.")]
    [InlineData("stock", 409, "Stock insuficiente de Lavandina 1L: hay 10 y se pidieron 11.")]
    [InlineData("concurrencia", 409, "Otro usuario modificó este registro. Volvé a cargarlo e intentá de nuevo.")]
    [InlineData("duplicado", 409, "Ya existe.")]
    [InlineData("indice-unico", 409, "Ya existe un registro con esos datos.")]
    [InlineData("externo", 503, "El servicio DolarApi no está disponible.")]
    public async Task ErrorEsperado_DevuelveProblemDetails(string tipo, int codigo, string detalle)
    {
        var response = await _factory.CreateClient().GetAsync($"/test/errores/{tipo}");
        using var problema = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(codigo, (int)response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(codigo, problema.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(detalle, problema.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task ErrorInesperado_OcultaElDetalleYLoDejaEnElLog()
    {
        var response = await _factory.CreateClient().GetAsync("/test/errores/inesperado");
        var cuerpo = await response.Content.ReadAsStringAsync();
        using var problema = JsonDocument.Parse(cuerpo);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.DoesNotContain("clave-secreta-interna", cuerpo);
        Assert.DoesNotContain("ErroresController", cuerpo);

        // El traceId de la respuesta permite encontrar el error completo en el log.
        var traceId = problema.RootElement.GetProperty("traceId").GetString()!;
        Assert.Contains(_factory.Logs, log => log.Contains(traceId) && log.Contains("clave-secreta-interna"));
    }

    [Fact]
    public async Task RequestLogging_RegistraElCodigoFinalSinLosParametros()
    {
        await _factory.CreateClient().GetAsync("/test/errores/logging?token=no-registrar");

        // El servidor escribe el log justo después de responder: se espera hasta un segundo.
        const string esperado = "GET /test/errores/logging respondió 500 en";
        for (var i = 0; i < 20 && !_factory.Logs.Any(log => log.Contains(esperado)); i++)
            await Task.Delay(50);

        var linea = Assert.Single(_factory.Logs, log => log.Contains(esperado));
        Assert.Contains("usuario: anónimo", linea);
        Assert.DoesNotContain("no-registrar", linea);
    }

    [Theory]
    [InlineData("/health")]
    [InlineData("/test/errores/stock")]
    public async Task Cors_PermiteAlFrontendLeerRespuestasYErrores(string ruta)
    {
        var response = await PedirDesde(Frontend, ruta);

        Assert.Equal(Frontend, Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
    }

    [Fact]
    public async Task Cors_NoPermiteOtrosSitios()
    {
        var response = await PedirDesde("https://otro-sitio.com", "/health");

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Theory]
    [InlineData("Development", HttpStatusCode.OK)]
    [InlineData("Production", HttpStatusCode.NotFound)]
    public async Task Swagger_SoloExisteEnDesarrollo(string entorno, HttpStatusCode esperado)
    {
        await using var factory = _factory.WithWebHostBuilder(builder => builder.UseEnvironment(entorno));

        // Se envía un token porque, sin él, una ruta inexistente responde 401 en vez de 404.
        var admin = await _factory.CrearClienteAdmin();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = admin.DefaultRequestHeaders.Authorization;

        var response = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(esperado, response.StatusCode);
    }

    private async Task<HttpResponseMessage> PedirDesde(string origen, string ruta)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, ruta);
        request.Headers.Add("Origin", origen);
        return await _factory.CreateClient().SendAsync(request);
    }
}
