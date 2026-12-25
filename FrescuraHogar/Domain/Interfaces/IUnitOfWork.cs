namespace Domain.Interfaces;

/// <summary>Confirma juntos todos los cambios de un caso de uso, o ninguno.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
