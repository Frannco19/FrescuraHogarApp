using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

/// <summary>
/// Los repositorios comparten el mismo DbContext en cada pedido, así que un solo
/// SaveChangesAsync guarda todos sus cambios en una transacción.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private const int MaxAttempts = 10;

    private readonly FrescuraHogarDbContext _dbContext;

    public UnitOfWork(FrescuraHogarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ExecuteInTransactionAsync(Func<Task> operation)
    {
        // Si operation falla, la transacción se descarta sin confirmar y PostgreSQL deshace todo.
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();
        await operation();
        await transaction.CommitAsync();
    }

    public async Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (DbUpdateConcurrencyException) when (attempt < MaxAttempts)
            {
                // Olvida los datos viejos, para que el próximo intento los lea de nuevo.
                _dbContext.ChangeTracker.Clear();

                // Espera al azar, para que dos pedidos no vuelvan a chocar al mismo tiempo.
                await Task.Delay(Random.Shared.Next(5, 25));
            }
        }
    }
}
