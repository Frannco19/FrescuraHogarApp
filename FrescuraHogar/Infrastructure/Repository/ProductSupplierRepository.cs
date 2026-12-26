using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class ProductSupplierRepository : BaseRepository<ProductSupplier>, IProductSupplierRepository
{
    public ProductSupplierRepository(FrescuraHogarDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<ProductSupplier?> GetByProductAndSupplier(int productId, int supplierId)
    {
        return await _dbContext.ProductSuppliers
            .FirstOrDefaultAsync(ps => ps.ProductId == productId && ps.SupplierId == supplierId);
    }

    public async Task<ProductSupplier?> GetBySupplierCode(int supplierId, string supplierCode)
    {
        return await _dbContext.ProductSuppliers
            .Include(ps => ps.Product)
            .FirstOrDefaultAsync(ps => ps.SupplierId == supplierId && ps.SupplierCode == supplierCode.Trim());
    }

    public async Task<List<ProductSupplier>> GetByProduct(int productId)
    {
        return await _dbContext.ProductSuppliers
            .Include(ps => ps.Supplier)
            .Where(ps => ps.ProductId == productId)
            .OrderBy(ps => ps.Supplier!.BusinessName)
            .ToListAsync();
    }

    public async Task<List<ProductSupplier>> GetBySupplier(int supplierId)
    {
        return await _dbContext.ProductSuppliers
            .Include(ps => ps.Product)
            .Where(ps => ps.SupplierId == supplierId)
            .ToListAsync();
    }

    public async Task<List<int>> GetProductIdsWithPreferred(List<int> productIds)
    {
        return await _dbContext.ProductSuppliers
            .Where(ps => ps.IsPreferred && productIds.Contains(ps.ProductId))
            .Select(ps => ps.ProductId)
            .ToListAsync();
    }

    public async Task<List<ProductSupplier>> GetPreferredInDollars()
    {
        return await _dbContext.ProductSuppliers
            .Include(ps => ps.Product)
            .Where(ps => ps.IsPreferred && ps.Currency == Currency.USD)
            .Where(ps => ps.Product!.IsActive && ps.Product.PricingStrategy != PricingStrategyType.Manual)
            .OrderBy(ps => ps.Product!.Name)
            .ToListAsync();
    }
}
