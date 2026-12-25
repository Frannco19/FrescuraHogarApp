using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

/// <summary>CRUD común. No guarda: los cambios se confirman con UnitOfWork.</summary>
public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
{
    protected readonly FrescuraHogarDbContext _dbContext;

    public BaseRepository(FrescuraHogarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<T>> GetAll()
    {
        return await _dbContext.Set<T>().OrderBy(item => item.Id).ToListAsync();
    }

    public async Task<T?> Get(int id)
    {
        return await _dbContext.Set<T>().FindAsync(id);
    }

    public void Add(T item)
    {
        _dbContext.Set<T>().Add(item);
    }

    public void Update(T item)
    {
        // Si la entidad salió de este DbContext, EF ya sabe qué columnas cambiaron.
        if (_dbContext.Entry(item).State == EntityState.Detached)
            _dbContext.Set<T>().Update(item);
    }

    public void Delete(T item)
    {
        _dbContext.Set<T>().Remove(item);
    }
}
