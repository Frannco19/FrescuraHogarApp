using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Tests.Fakes;

/// <summary>Repositorio en memoria. También hace de IUnitOfWork y asigna los Id, como la base de datos.</summary>
public class FakeUserRepository : IUserRepository, IUnitOfWork
{
    private readonly List<User> _users = [];

    public Task<List<User>> GetAll() => Task.FromResult(_users.ToList());

    public Task<User?> Get(int id) => Task.FromResult(_users.Find(u => u.Id == id));

    public Task<User?> GetByEmail(string email) =>
        Task.FromResult(_users.Find(u => u.Email == email.Trim().ToLowerInvariant()));

    public Task<bool> ActiveAdminExists() => Task.FromResult(_users.Exists(u => u is { Role: Role.Admin, IsActive: true }));

    public void Add(User item) => _users.Add(item);

    public void Update(User item)
    {
    }

    public void Delete(User item) => _users.Remove(item);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        for (var i = 0; i < _users.Count; i++)
            typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(_users[i], i + 1);

        return Task.FromResult(0);
    }
}
