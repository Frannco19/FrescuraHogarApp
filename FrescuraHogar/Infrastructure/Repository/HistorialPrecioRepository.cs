using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

/// <summary>No hereda de BaseRepository porque estos registros no se editan ni se borran.</summary>
public class HistorialPrecioRepository : IHistorialPrecioRepository
{
    private readonly FrescuraHogarDbContext _dbContext;

    public HistorialPrecioRepository(FrescuraHogarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(HistorialPrecio item)
    {
        _dbContext.HistorialPrecios.Add(item);
    }

    public async Task<List<HistorialPrecio>> GetByProducto(int productoId)
    {
        return await _dbContext.HistorialPrecios
            .AsNoTracking()
            .Include(item => item.Usuario)
            .Where(item => item.ProductoId == productoId)
            .OrderByDescending(item => item.FechaCreacion)
            .ThenByDescending(item => item.Id)
            .ToListAsync();
    }
}
