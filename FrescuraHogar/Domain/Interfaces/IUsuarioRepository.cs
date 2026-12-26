using Domain.Entities;

namespace Domain.Interfaces;

public interface IUsuarioRepository : IBaseRepository<Usuario>
{
    Task<Usuario?> GetByEmail(string email);
    Task<bool> ExisteAdminActivo();
}
