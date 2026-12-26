using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

/// <summary>No hereda de BaseRepository porque estos registros no se editan ni se borran.</summary>
public class StockMovementRepository : IStockMovementRepository
{
    private readonly FrescuraHogarDbContext _dbContext;

    public StockMovementRepository(FrescuraHogarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(StockMovement item)
    {
        _dbContext.StockMovements.Add(item);
    }

    public async Task<(List<StockMovement> Items, int Total)> GetByProduct(int productId, int page, int pageSize)
    {
        var query = _dbContext.StockMovements.AsNoTracking().Where(item => item.ProductId == productId);

        var total = await query.CountAsync();
        var items = await query
            .Include(item => item.User)
            .Include(item => item.Supplier)
            .OrderByDescending(item => item.CreatedAt)
            .ThenByDescending(item => item.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }
}
