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

    public async Task<List<StockMovement>> GetByProduct(int productId)
    {
        return await _dbContext.StockMovements
            .AsNoTracking()
            .Include(item => item.User)
            .Where(item => item.ProductId == productId)
            .OrderByDescending(item => item.CreatedAt)
            .ThenByDescending(item => item.Id)
            .ToListAsync();
    }
}
