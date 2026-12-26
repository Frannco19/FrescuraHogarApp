using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Web.Tests.Helpers;

namespace Web.Tests.Endpoints;

public class PriceEndpointTests : IClassFixture<FrescuraHogarApiFactory>
{
    private readonly FrescuraHogarApiFactory _factory;

    public PriceEndpointTests(FrescuraHogarApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Admin_ChangesPrices_AndEmployeeCanOnlyRead()
    {
        var admin = await _factory.CreateAdminClient();
        var categoryId = await Create(admin, "/api/category", new { name = "Limpieza" });
        var productId = await Create(admin, "/api/product",
            new { internalCode = "LAV-1", name = "Lavandina 1L", categoryId, unitOfMeasure = "unidad" });
        var supplierId = await Create(admin, "/api/supplier",
            new { businessName = "Mayorista Sur", cuit = "30-12345678-9" });
        var url = $"/api/price/product/{productId}";

        var cost = await admin.PutAsJsonAsync(
            $"{url}/supplier/{supplierId}", new { supplierCode = "A-1", cost = 1000 });
        Assert.Equal(HttpStatusCode.OK, cost.StatusCode);

        var sale = await admin.PutAsJsonAsync($"{url}/sale", new { strategy = "PercentageMargin", value = 40 });
        Assert.Equal(1400, (await ReadJson(sale)).GetProperty("salePrice").GetDecimal());

        await Create(admin, "/api/user",
            new { username = "Ana", email = "ana@test.com", password = FrescuraHogarApiFactory.Password, role = "Employee" });
        var employee = await _factory.CreateClientFor("ana@test.com");

        Assert.Equal(HttpStatusCode.OK, (await employee.GetAsync(url)).StatusCode);
        var history = await ReadJson(await employee.GetAsync($"{url}/history"));
        Assert.Equal(["Sale", "Cost"], history.EnumerateArray().Select(h => h.GetProperty("priceType").GetString()));

        Assert.Equal(HttpStatusCode.OK, (await employee.GetAsync("/api/exchange-rate")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsync("/api/price/recalculate", null)).StatusCode);

        Assert.Equal(HttpStatusCode.Forbidden, (await employee.PostAsync("/api/price/recalculate", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await employee.PutAsJsonAsync($"{url}/sale", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await employee.PutAsJsonAsync($"{url}/supplier/{supplierId}", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await employee.PutAsync($"{url}/supplier/{supplierId}/preferred", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await employee.DeleteAsync($"{url}/supplier/{supplierId}")).StatusCode);
    }

    [Theory]
    [InlineData("sale", """{ "value": 40 }""")]
    [InlineData("sale", """{ "strategy": "Inventada", "value": 40 }""")]
    [InlineData("supplier/1", """{ "supplierCode": "A-1", "cost": 0 }""")]
    public async Task InvalidRequest_Returns400(string path, string json)
    {
        var admin = await _factory.CreateAdminClient();

        var response = await admin.PutAsync(
            $"/api/price/product/1/{path}", new StringContent(json, null, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<int> Create(HttpClient client, string url, object request)
    {
        var response = await client.PostAsJsonAsync(url, request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await ReadJson(response)).GetProperty("id").GetInt32();
    }

    private static async Task<JsonElement> ReadJson(HttpResponseMessage response)
    {
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
    }
}
