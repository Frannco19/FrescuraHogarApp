using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Tests.Fakes;

/// <summary>Repositorio en memoria. También hace de IUnitOfWork y asigna los Id, como la base de datos.</summary>
public class FakeUsuarioRepository : IUsuarioRepository, IUnitOfWork
{
    private readonly List<Usuario> _usuarios = [];

    public Task<List<Usuario>> GetAll() => Task.FromResult(_usuarios.ToList());

    public Task<Usuario?> Get(int id) => Task.FromResult(_usuarios.Find(u => u.Id == id));

    public Task<Usuario?> GetByEmail(string email) =>
        Task.FromResult(_usuarios.Find(u => u.Email == email.Trim().ToLowerInvariant()));

    public Task<bool> ExisteAdminActivo() => Task.FromResult(_usuarios.Exists(u => u is { Rol: Rol.Admin, Activo: true }));

    public void Add(Usuario item) => _usuarios.Add(item);

    public void Update(Usuario item)
    {
    }

    public void Delete(Usuario item) => _usuarios.Remove(item);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        for (var i = 0; i < _usuarios.Count; i++)
            typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(_usuarios[i], i + 1);

        return Task.FromResult(0);
    }
}
