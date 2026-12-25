using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

/// <summary>No hereda de BaseRepository porque estos registros no se editan ni se borran.</summary>
public class MovimientoStockRepository : IMovimientoStockRepository
{
    private readonly FrescuraHogarDbContext _dbContext;

    public MovimientoStockRepository(FrescuraHogarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(MovimientoStock item)
    {
        _dbContext.MovimientosStock.Add(item);
    }

    public async Task<List<MovimientoStock>> GetByProducto(int productoId)
    {
        return await _dbContext.MovimientosStock
            .AsNoTracking()
            .Include(item => item.Usuario)
            .Where(item => item.ProductoId == productoId)
            .OrderByDescending(item => item.FechaCreacion)
            .ThenByDescending(item => item.Id)
            .ToListAsync();
    }
}
