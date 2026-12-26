using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Web.Tests.Helpers;

namespace Web.Tests.Endpoints;

public class StockEndpointTests : IClassFixture<FrescuraHogarApiFactory>
{
    private readonly FrescuraHogarApiFactory _factory;

    public StockEndpointTests(FrescuraHogarApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Employee_CanRegisterAndReadMovements()
    {
        var admin = await _factory.CreateAdminClient();
        var category = await Post(admin, "/api/category", new { name = "Limpieza" });
        var product = await Post(admin, "/api/product", new
        {
            internalCode = "LAV-1", name = "Lavandina 1L", categoryId = category.GetProperty("id").GetInt32(),
            unitOfMeasure = "unidad", minimumStock = 5
        });
        await Post(admin, "/api/user",
            new { username = "Ana", email = "ana@test.com", password = FrescuraHogarApiFactory.Password, role = "Employee" });
        var employee = await _factory.CreateClientFor("ana@test.com");
        var url = $"/api/stock/product/{product.GetProperty("id").GetInt32()}";

        await Post(employee, $"{url}/entry", new { quantity = 10 });
        var exit = await Post(employee, $"{url}/exit", new { quantity = 6, reason = "Venta" });
        Assert.Equal(4, exit.GetProperty("currentStock").GetDecimal());
        Assert.True(exit.GetProperty("hasLowStock").GetBoolean());

        var tooMany = await employee.PostAsJsonAsync($"{url}/exit", new { quantity = 5 });
        Assert.Equal(HttpStatusCode.Conflict, tooMany.StatusCode);

        var movements = await employee.GetFromJsonAsync<JsonElement>($"{url}/movements");
        Assert.Equal(2, movements.GetProperty("total").GetInt32());
        Assert.Equal("Ana", movements.GetProperty("items")[0].GetProperty("username").GetString());
        Assert.Equal(1, (await employee.GetFromJsonAsync<JsonElement>("/api/stock/low")).GetArrayLength());
    }

    [Theory]
    [InlineData("entry", """{ "quantity": 0 }""")]
    [InlineData("exit", """{ "quantity": -1 }""")]
    [InlineData("adjustment", """{ "reason": "Recuento" }""")]
    [InlineData("adjustment", """{ "countedStock": 5 }""")]
    public async Task InvalidRequest_Returns400(string path, string json)
    {
        var admin = await _factory.CreateAdminClient();

        var response = await admin.PostAsync(
            $"/api/stock/product/1/{path}", new StringContent(json, null, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<JsonElement> Post(HttpClient client, string url, object request)
    {
        var response = await client.PostAsJsonAsync(url, request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}
