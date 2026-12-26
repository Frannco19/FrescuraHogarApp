using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

/// <summary>No hereda de BaseRepository porque estos registros no se editan ni se borran.</summary>
public class PriceHistoryRepository : IPriceHistoryRepository
{
    private readonly FrescuraHogarDbContext _dbContext;

    public PriceHistoryRepository(FrescuraHogarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(PriceHistory item)
    {
        _dbContext.PriceHistory.Add(item);
    }

    public async Task<List<PriceHistory>> GetByProduct(int productId)
    {
        return await _dbContext.PriceHistory
            .AsNoTracking()
            .Include(item => item.User)
            .Include(item => item.ProductSupplier!.Supplier)
            .Where(item => item.ProductId == productId)
            .OrderByDescending(item => item.CreatedAt)
            .ThenByDescending(item => item.Id)
            .ToListAsync();
    }
}
