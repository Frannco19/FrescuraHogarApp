using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Tests.Fakes;

public class FakeProductSupplierRepository : FakeRepository<ProductSupplier>, IProductSupplierRepository
{
    private readonly IProductRepository _products;
    private readonly ISupplierRepository _suppliers;

    public FakeProductSupplierRepository(IProductRepository products, ISupplierRepository suppliers)
    {
        _products = products;
        _suppliers = suppliers;
    }

    public async Task<ProductSupplier?> GetByProductAndSupplier(int productId, int supplierId) =>
        (await GetByProduct(productId)).Find(ps => ps.SupplierId == supplierId);

    public async Task<ProductSupplier?> GetBySupplierCode(int supplierId, string supplierCode)
    {
        var found = _items.Find(ps => ps.SupplierId == supplierId && ps.SupplierCode == supplierCode.Trim());
        return found is null ? null : await LoadRelated(found);
    }

    public async Task<List<ProductSupplier>> GetByProduct(int productId)
    {
        var found = _items.Where(ps => ps.ProductId == productId).ToList();

        foreach (var productSupplier in found)
            await LoadRelated(productSupplier);

        return found;
    }

    public async Task<List<ProductSupplier>> GetBySupplier(int supplierId)
    {
        var found = _items.FindAll(ps => ps.SupplierId == supplierId);

        foreach (var productSupplier in found)
            await LoadRelated(productSupplier);

        return found;
    }

    public Task<List<int>> GetProductIdsWithPreferred(List<int> productIds) => Task.FromResult(
        _items.Where(ps => ps.IsPreferred && productIds.Contains(ps.ProductId)).Select(ps => ps.ProductId).ToList());

    public async Task<List<ProductSupplier>> GetPreferredInDollars()
    {
        var found = _items.Where(ps => ps.IsPreferred && ps.Currency == Currency.USD).ToList();

        foreach (var productSupplier in found)
            await LoadRelated(productSupplier);

        return found.FindAll(ps =>
            ps.Product!.IsActive && ps.Product.PricingStrategy != PricingStrategyType.Manual);
    }

    private async Task<ProductSupplier> LoadRelated(ProductSupplier item)
    {
        typeof(ProductSupplier).GetProperty(nameof(ProductSupplier.Product))!
            .SetValue(item, await _products.Get(item.ProductId));
        typeof(ProductSupplier).GetProperty(nameof(ProductSupplier.Supplier))!
            .SetValue(item, await _suppliers.Get(item.SupplierId));

        return item;
    }
}

public class FakePriceHistoryRepository : IPriceHistoryRepository
{
    private readonly IUserRepository _users;
    private readonly List<PriceHistory> _items = [];

    public FakePriceHistoryRepository(IUserRepository users)
    {
        _users = users;
    }

    public void Add(PriceHistory item) => _items.Add(item);

    public async Task<List<PriceHistory>> GetByProduct(int productId)
    {
        var found = _items.Where(h => h.ProductId == productId).Reverse().ToList();

        foreach (var item in found)
            typeof(PriceHistory).GetProperty(nameof(PriceHistory.User))!
                .SetValue(item, await _users.Get(item.UserId));

        return found;
    }
}
