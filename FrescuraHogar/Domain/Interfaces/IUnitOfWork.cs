namespace Domain.Interfaces;

/// <summary>Confirma juntos todos los cambios de un caso de uso, o ninguno.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Para los casos que necesitan guardar más de una vez: si algo falla, se deshace todo.
    /// </summary>
    Task ExecuteInTransactionAsync(Func<Task> operation);

    /// <summary>
    /// Si otro usuario modificó los mismos datos, repite la operación con los valores actuales.
    /// La operación tiene que leer todo lo que usa y guardar una sola vez.
    /// </summary>
    Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation);
}
