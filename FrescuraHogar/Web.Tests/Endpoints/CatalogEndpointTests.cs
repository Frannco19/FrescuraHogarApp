using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Web.Tests.Helpers;

namespace Web.Tests.Endpoints;

public class CatalogEndpointTests : IClassFixture<FrescuraHogarApiFactory>
{
    private readonly FrescuraHogarApiFactory _factory;

    public CatalogEndpointTests(FrescuraHogarApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Admin_CanCreateUpdateAndDeactivateAProduct()
    {
        var admin = await _factory.CreateAdminClient();
        var categoryId = await Create(admin, "/api/category", new { name = "Limpieza" });
        var productId = await Create(admin, "/api/product", Product("LAV-1", categoryId, "Lavandina 1L"));

        var update = await admin.PutAsJsonAsync($"/api/product/{productId}", Product("LAV-1", categoryId, "Lavandina 2L"));
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);

        var page = await GetJson(admin, "/api/product?search=lavandina");
        var item = Assert.Single(page.GetProperty("items").EnumerateArray());
        Assert.Equal("Lavandina 2L", item.GetProperty("name").GetString());
        Assert.Equal("Limpieza", item.GetProperty("categoryName").GetString());
        Assert.Equal("Manual", item.GetProperty("pricingStrategy").GetString());
        Assert.Equal(1, page.GetProperty("totalPages").GetInt32());

        var delete = await admin.DeleteAsync($"/api/product/{productId}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(0, (await GetJson(admin, "/api/product?search=lavandina")).GetProperty("total").GetInt32());
        Assert.Equal(1, (await GetJson(admin, "/api/product?search=lavandina&includeInactive=true"))
            .GetProperty("total").GetInt32());
    }

    [Theory]
    [InlineData("category")]
    [InlineData("product")]
    [InlineData("supplier")]
    public async Task Employee_CanReadButNotModify(string resource)
    {
        var admin = await _factory.CreateAdminClient();
        var email = $"{resource}@test.com";
        await Create(admin, "/api/user",
            new { username = "Ana", email, password = FrescuraHogarApiFactory.Password, role = "Employee" });
        var employee = await _factory.CreateClientFor(email);

        Assert.Equal(HttpStatusCode.OK, (await employee.GetAsync($"/api/{resource}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await employee.PostAsJsonAsync($"/api/{resource}", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await employee.PutAsJsonAsync($"/api/{resource}/1", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await employee.PutAsync($"/api/{resource}/1/activate", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await employee.DeleteAsync($"/api/{resource}/1")).StatusCode);
    }

    [Fact]
    public async Task Supplier_WithInvalidCuit_Returns400()
    {
        var admin = await _factory.CreateAdminClient();

        var response = await admin.PostAsJsonAsync("/api/supplier", new { businessName = "Mayorista", cuit = "123" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("pageSize=1000")]
    public async Task ProductSearch_WithInvalidPage_Returns400(string query)
    {
        var admin = await _factory.CreateAdminClient();

        var response = await admin.GetAsync($"/api/product?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static object Product(string internalCode, int categoryId, string name) =>
        new { internalCode, name, categoryId, unitOfMeasure = "unidad", minimumStock = 5 };

    private static async Task<int> Create(HttpClient client, string url, object request)
    {
        var response = await client.PostAsJsonAsync(url, request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetInt32();
    }

    private static async Task<JsonElement> GetJson(HttpClient client, string url)
    {
        return JsonDocument.Parse(await client.GetStringAsync(url)).RootElement;
    }
}
