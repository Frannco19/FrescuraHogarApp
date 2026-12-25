using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class ProductoProveedorRepository : BaseRepository<ProductoProveedor>, IProductoProveedorRepository
{
    public ProductoProveedorRepository(FrescuraHogarDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<ProductoProveedor?> GetByProductoYProveedor(int productoId, int proveedorId)
    {
        return await _dbContext.ProductoProveedor
            .FirstOrDefaultAsync(pp => pp.ProductoId == productoId && pp.ProveedorId == proveedorId);
    }

    public async Task<ProductoProveedor?> GetByCodigoProveedor(int proveedorId, string codigoProveedor)
    {
        return await _dbContext.ProductoProveedor
            .Include(pp => pp.Producto)
            .FirstOrDefaultAsync(pp => pp.ProveedorId == proveedorId && pp.CodigoProveedor == codigoProveedor.Trim());
    }

    public async Task<List<ProductoProveedor>> GetByProducto(int productoId)
    {
        return await _dbContext.ProductoProveedor
            .Include(pp => pp.Proveedor)
            .Where(pp => pp.ProductoId == productoId)
            .OrderBy(pp => pp.Proveedor!.RazonSocial)
            .ToListAsync();
    }
}
