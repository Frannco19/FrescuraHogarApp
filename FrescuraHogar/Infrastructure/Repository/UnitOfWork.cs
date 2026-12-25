using Domain.Interfaces;

namespace Infrastructure.Repository;

/// <summary>
/// Los repositorios comparten el mismo DbContext en cada pedido, así que un solo
/// SaveChangesAsync guarda todos sus cambios en una transacción.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly FrescuraHogarDbContext _dbContext;

    public UnitOfWork(FrescuraHogarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
