using Domain.Entities;
using Domain.Interfaces;

namespace Application.Tests.Fakes;

public class FakeSupplierRepository : FakeRepository<Supplier>, ISupplierRepository
{
    public Task<Supplier?> GetByCuit(string cuit) =>
        Task.FromResult(_items.Find(s => s.Cuit == cuit.Replace("-", "")));
}

public class FakeCategoryRepository : FakeRepository<Category>, ICategoryRepository
{
    public FakeProductRepository? Products { get; set; }

    public Task<Category?> GetByName(string name) =>
        Task.FromResult(_items.Find(c => c.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)));

    public async Task<bool> HasActiveProducts(int categoryId) =>
        Products is not null && (await Products.GetAll()).Exists(p => p.CategoryId == categoryId && p.IsActive);
}

public class FakeProductRepository : FakeRepository<Product>, IProductRepository
{
    private readonly FakeCategoryRepository _categories;

    public FakeProductRepository(FakeCategoryRepository categories)
    {
        _categories = categories;
        categories.Products = this;
    }

    public async Task<(List<Product> Items, int Total)> Search(
        int? categoryId, string? text, bool includeInactive, int page, int pageSize)
    {
        var found = _items
            .Where(p => p.IsActive || includeInactive)
            .Where(p => categoryId is null || p.CategoryId == categoryId)
            .Where(p => text is null || p.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var product in found)
            await GetWithCategory(product.Id);

        return (found.Skip((page - 1) * pageSize).Take(pageSize).ToList(), found.Count);
    }

    public async Task<Product?> GetWithCategory(int id)
    {
        var product = await Get(id);

        if (product is not null)
            typeof(Product).GetProperty(nameof(Product.Category))!
                .SetValue(product, await _categories.Get(product.CategoryId));

        return product;
    }

    public Task<Product?> GetByInternalCode(string internalCode) =>
        Task.FromResult(_items.Find(p => p.InternalCode == internalCode.Trim()));

    public Task<List<Product>> GetByInternalCodes(List<string> internalCodes) =>
        Task.FromResult(_items.FindAll(p => internalCodes.Contains(p.InternalCode)));

    public Task<Product?> GetByBarcode(string barcode) =>
        Task.FromResult(_items.Find(p => p.Barcode == barcode.Trim()));

    public async Task<List<Product>> GetLowStock()
    {
        var found = _items.Where(p => p.IsActive && p.HasLowStock).ToList();

        foreach (var product in found)
            await GetWithCategory(product.Id);

        return found;
    }
}
