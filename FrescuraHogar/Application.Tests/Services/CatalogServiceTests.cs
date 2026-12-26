using Application.Models.Requests;
using Application.Services;
using Application.Tests.Fakes;
using Domain.Exceptions;

namespace Application.Tests.Services;

public class CatalogServiceTests
{
    private readonly FakeCategoryRepository _categories = new();
    private readonly FakeProductRepository _products;
    private readonly CategoryService _categoryService;
    private readonly ProductService _productService;
    private readonly SupplierService _supplierService;

    public CatalogServiceTests()
    {
        var unitOfWork = new FakeUnitOfWork();
        _products = new FakeProductRepository(_categories);
        _categoryService = new CategoryService(_categories, unitOfWork);
        _productService = new ProductService(_products, _categories, unitOfWork);
        _supplierService = new SupplierService(new FakeSupplierRepository(), unitOfWork);
    }

    [Fact]
    public async Task CreateCategory_WithDuplicateName_ThrowsIgnoringCase()
    {
        await CreateCategory("Limpieza");

        await Assert.ThrowsAsync<DuplicateEntityException>(() => CreateCategory("LIMPIEZA"));
    }

    [Fact]
    public async Task DeactivateCategory_WithActiveProducts_ThrowsUntilTheyAreDeactivated()
    {
        var categoryId = await CreateCategory("Limpieza");
        var product = await _productService.Create(Product("LAV-1", categoryId));

        await Assert.ThrowsAsync<DomainValidationException>(() => _categoryService.Deactivate(categoryId));

        await _productService.Deactivate(product.Id);
        await _categoryService.Deactivate(categoryId);
        Assert.False((await _categoryService.Get(categoryId)).IsActive);
    }

    [Fact]
    public async Task CreateProduct_WithDuplicateCodeOrBarcode_Throws()
    {
        var categoryId = await CreateCategory("Limpieza");
        await _productService.Create(Product("LAV-1", categoryId, barcode: "779001"));

        await Assert.ThrowsAsync<DuplicateEntityException>(
            () => _productService.Create(Product("LAV-1", categoryId)));
        await Assert.ThrowsAsync<DuplicateEntityException>(
            () => _productService.Create(Product("LAV-2", categoryId, barcode: "779001")));
    }

    [Fact]
    public async Task CreateProduct_WithInactiveOrMissingCategory_Throws()
    {
        var categoryId = await CreateCategory("Limpieza");
        await _categoryService.Deactivate(categoryId);

        await Assert.ThrowsAsync<DomainValidationException>(
            () => _productService.Create(Product("LAV-1", categoryId)));
        await Assert.ThrowsAsync<DomainValidationException>(
            () => _productService.Create(Product("LAV-1", categoryId: 99)));
    }

    [Fact]
    public async Task UpdateProduct_KeepingItsCodes_ChangesDetailsButNotStock()
    {
        var categoryId = await CreateCategory("Limpieza");
        var product = await _productService.Create(Product("LAV-1", categoryId, barcode: "779001"));
        (await _products.Get(product.Id))!.RegisterEntry(10, userId: 1);

        var request = Product("LAV-1", categoryId, barcode: "779001");
        request.Name = "Lavandina 2L";
        var updated = await _productService.Update(product.Id, request);

        Assert.Equal("Lavandina 2L", updated.Name);
        Assert.Equal("Limpieza", updated.CategoryName);
        Assert.Equal(10, updated.CurrentStock);
    }

    [Fact]
    public async Task UpdateProduct_ThatDoesNotExist_Throws()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _productService.Update(99, Product("X", 1)));
    }

    [Fact]
    public async Task CreateSupplier_WithSameCuitWithoutDashes_Throws()
    {
        var created = await _supplierService.Create(Supplier("30-12345678-9"));
        Assert.Equal("30123456789", created.Cuit);

        await Assert.ThrowsAsync<DuplicateEntityException>(() => _supplierService.Create(Supplier("30123456789")));
    }

    private async Task<int> CreateCategory(string name)
    {
        return (await _categoryService.Create(new CategoryRequest { Name = name })).Id;
    }

    private static ProductRequest Product(string internalCode, int categoryId, string? barcode = null) => new()
    {
        InternalCode = internalCode,
        Name = "Lavandina 1L",
        CategoryId = categoryId,
        UnitOfMeasure = "unidad",
        MinimumStock = 5,
        Barcode = barcode
    };

    private static SupplierRequest Supplier(string cuit) => new() { BusinessName = "Mayorista", Cuit = cuit };
}
