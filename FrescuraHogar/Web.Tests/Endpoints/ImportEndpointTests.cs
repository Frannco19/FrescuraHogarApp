using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Web.Tests.Helpers;

namespace Web.Tests.Endpoints;

public class ImportEndpointTests : IClassFixture<FrescuraHogarApiFactory>
{
    private readonly FrescuraHogarApiFactory _factory;

    public ImportEndpointTests(FrescuraHogarApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Admin_PreviewsAndConfirms_ButEmployeeCannotImport()
    {
        var admin = await _factory.CreateAdminClient();
        var categoryId = await Create(admin, "/api/category", new { name = "Limpieza" });
        await Create(admin, "/api/product",
            new { internalCode = "LAV-1", name = "Lavandina 1L", categoryId, unitOfMeasure = "unidad" });
        var supplierId = await Create(admin, "/api/supplier", new { businessName = "Mayorista", cuit = "30123456789" });
        var url = $"/api/import/prices?supplierId={supplierId}";
        const string good = "Codigo;Codigo interno;Costo\nA-1;LAV-1;1000";
        const string bad = good + "\nA-2;;gratis";

        var preview = await Upload(admin, url, good);
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        var body = await preview.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(body.GetProperty("applied").GetBoolean());
        Assert.Equal("New", body.GetProperty("rows")[0].GetProperty("status").GetString());

        Assert.Equal(HttpStatusCode.OK, (await Upload(admin, url, bad)).StatusCode);
        var rejected = await Upload(admin, $"{url}&confirm=true", bad);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);
        Assert.Equal(1, (await rejected.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors").GetInt32());

        var confirmed = await Upload(admin, $"{url}&confirm=true", good);
        Assert.True((await confirmed.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("applied").GetBoolean());

        await admin.PostAsJsonAsync("/api/user",
            new { username = "Ana", email = "ana@test.com", password = FrescuraHogarApiFactory.Password, role = "Employee" });
        var employee = await _factory.CreateClientFor("ana@test.com");
        Assert.Equal(HttpStatusCode.Forbidden, (await Upload(employee, url, good)).StatusCode);
    }

    [Fact]
    public async Task WithoutFileOrWithWrongFormat_Returns400()
    {
        var admin = await _factory.CreateAdminClient();

        var noFile = await admin.PostAsync("/api/import/prices?supplierId=1", new MultipartFormDataContent());
        Assert.Equal(HttpStatusCode.BadRequest, noFile.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await Upload(admin, "/api/import/prices?supplierId=1", "x", "lista.xls")).StatusCode);
    }

    private static async Task<HttpResponseMessage> Upload(
        HttpClient client, string url, string text, string fileName = "lista.csv")
    {
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(text), "file", fileName);
        return await client.PostAsync(url, form);
    }

    private static async Task<int> Create(HttpClient client, string url, object request)
    {
        var response = await client.PostAsJsonAsync(url, request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
    }
}
