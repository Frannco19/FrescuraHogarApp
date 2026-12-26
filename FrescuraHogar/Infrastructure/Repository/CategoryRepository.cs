using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
{
    public CategoryRepository(FrescuraHogarDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Category?> GetByName(string name)
    {
        return await _dbContext.Categories.FirstOrDefaultAsync(c => c.Name == name.Trim());
    }
}
