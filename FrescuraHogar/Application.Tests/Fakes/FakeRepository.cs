using Domain.Entities;
using Domain.Interfaces;

namespace Application.Tests.Fakes;

/// <summary>Repositorio en memoria. Asigna los Id al agregar, como la base de datos.</summary>
public class FakeRepository<T> : IBaseRepository<T> where T : BaseEntity
{
    protected readonly List<T> _items = [];

    public Task<List<T>> GetAll() => Task.FromResult(_items.ToList());

    public Task<T?> Get(int id) => Task.FromResult(_items.Find(item => item.Id == id));

    public void Add(T item)
    {
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(item, _items.Count + 1);
        _items.Add(item);
    }

    public void Update(T item)
    {
    }

    public void Delete(T item) => _items.Remove(item);
}

public class FakeUnitOfWork : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);

    public Task ExecuteInTransactionAsync(Func<Task> operation) => operation();

    public Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation) => operation();
}
