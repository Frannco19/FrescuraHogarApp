using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class CategoriaRepository : BaseRepository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(FrescuraHogarDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Categoria?> GetByNombre(string nombre)
    {
        return await _dbContext.Categorias.FirstOrDefaultAsync(c => c.Nombre == nombre.Trim());
    }
}
