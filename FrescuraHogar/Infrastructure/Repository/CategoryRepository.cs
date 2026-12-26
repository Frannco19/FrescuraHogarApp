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
        var normalizedName = name.Trim().ToLower();
        return await _dbContext.Categories.FirstOrDefaultAsync(c => c.Name.ToLower() == normalizedName);
    }

    public async Task<bool> HasActiveProducts(int categoryId)
    {
        return await _dbContext.Products.AnyAsync(p => p.CategoryId == categoryId && p.IsActive);
    }
}
