using Domain.Entities;

namespace Domain.Interfaces;

/// <summary>Operaciones comunes. Los cambios se confirman con IUnitOfWork.</summary>
public interface IBaseRepository<T> where T : BaseEntity
{
    Task<List<T>> GetAll();
    Task<T?> Get(int id);
    void Add(T item);
    void Update(T item);
    void Delete(T item);
}
