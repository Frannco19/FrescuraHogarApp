using Domain.Entities;
using Domain.Interfaces;

namespace Application.Tests.Fakes;

public class FakeStockMovementRepository : IStockMovementRepository
{
    private readonly IUserRepository _users;
    private readonly ISupplierRepository _suppliers;
    private readonly List<StockMovement> _items = [];

    public FakeStockMovementRepository(IUserRepository users, ISupplierRepository suppliers)
    {
        _users = users;
        _suppliers = suppliers;
    }

    public void Add(StockMovement item) => _items.Add(item);

    public async Task<(List<StockMovement> Items, int Total)> GetByProduct(int productId, int page, int pageSize)
    {
        var found = _items.Where(m => m.ProductId == productId).Reverse().ToList();

        foreach (var item in found)
        {
            typeof(StockMovement).GetProperty(nameof(StockMovement.User))!
                .SetValue(item, await _users.Get(item.UserId));
            typeof(StockMovement).GetProperty(nameof(StockMovement.Supplier))!
                .SetValue(item, await _suppliers.Get(item.SupplierId ?? 0));
        }

        return (found.Skip((page - 1) * pageSize).Take(pageSize).ToList(), found.Count);
    }
}
