using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class UsuarioRepository : BaseRepository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(FrescuraHogarDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Usuario?> GetByEmail(string email)
    {
        var emailNormalizado = email.Trim().ToLowerInvariant();
        return await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Email == emailNormalizado);
    }

    public async Task<bool> ExisteAdminActivo()
    {
        return await _dbContext.Usuarios.AnyAsync(u => u.Rol == Rol.Admin && u.Activo);
    }
}
