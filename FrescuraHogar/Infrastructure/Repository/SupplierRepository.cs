using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class SupplierRepository : BaseRepository<Supplier>, ISupplierRepository
{
    public SupplierRepository(FrescuraHogarDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Supplier?> GetByCuit(string cuit)
    {
        var digits = cuit.Replace("-", "").Replace(" ", "");
        return await _dbContext.Suppliers.FirstOrDefaultAsync(s => s.Cuit == digits);
    }
}
