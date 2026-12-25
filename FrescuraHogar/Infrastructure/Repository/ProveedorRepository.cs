using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class ProveedorRepository : BaseRepository<Proveedor>, IProveedorRepository
{
    public ProveedorRepository(FrescuraHogarDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Proveedor?> GetByCuit(string cuit)
    {
        var soloNumeros = cuit.Replace("-", "").Replace(" ", "");
        return await _dbContext.Proveedores.FirstOrDefaultAsync(p => p.Cuit == soloNumeros);
    }
}
