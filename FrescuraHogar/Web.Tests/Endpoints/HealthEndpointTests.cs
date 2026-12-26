using System.Net;
using Web.Tests.Helpers;

namespace Web.Tests.Endpoints;

public class HealthEndpointTests : IClassFixture<FrescuraHogarApiFactory>
{
    private readonly FrescuraHogarApiFactory _factory;

    public HealthEndpointTests(FrescuraHogarApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_CuandoLaApiEstaActiva_DevuelveOk()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
