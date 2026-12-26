using Domain.Entities;

namespace Domain.Interfaces;

public interface IProductSupplierRepository : IBaseRepository<ProductSupplier>
{
    Task<ProductSupplier?> GetByProductAndSupplier(int productId, int supplierId);

    /// <summary>Lo usa la importación para encontrar el producto de cada fila.</summary>
    Task<ProductSupplier?> GetBySupplierCode(int supplierId, string supplierCode);

    /// <summary>Todos los proveedores de un producto, para comparar costos.</summary>
    Task<List<ProductSupplier>> GetByProduct(int productId);
}
