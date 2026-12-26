using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class ProductRepository : BaseRepository<Product>, IProductRepository
{
    public ProductRepository(FrescuraHogarDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<(List<Product> Items, int Total)> Search(
        int? categoryId, string? text, bool includeInactive, int page, int pageSize)
    {
        var query = _dbContext.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive || includeInactive);

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(text))
        {
            var search = text.Trim();
            var pattern = $"%{EscapeLike(search)}%";

            // ILike busca sin distinguir mayúsculas de minúsculas.
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, pattern, "\\") ||
                EF.Functions.ILike(p.InternalCode, pattern, "\\") ||
                p.Barcode == search);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<Product?> GetWithCategory(int id)
    {
        return await _dbContext.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product?> GetByInternalCode(string internalCode)
    {
        return await _dbContext.Products.FirstOrDefaultAsync(p => p.InternalCode == internalCode.Trim());
    }

    public async Task<List<Product>> GetByInternalCodes(List<string> internalCodes)
    {
        return await _dbContext.Products.Where(p => internalCodes.Contains(p.InternalCode)).ToListAsync();
    }

    public async Task<Product?> GetByBarcode(string barcode)
    {
        return await _dbContext.Products.FirstOrDefaultAsync(p => p.Barcode == barcode.Trim());
    }

    public async Task<List<Product>> GetLowStock()
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.CurrentStock <= p.MinimumStock)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    // % y _ son comodines en LIKE: se escapan para buscarlos como texto común.
    private static string EscapeLike(string text)
    {
        return text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
    }
}
