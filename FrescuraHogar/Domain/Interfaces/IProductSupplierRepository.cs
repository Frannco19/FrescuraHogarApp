using Domain.Entities;

namespace Domain.Interfaces;

public interface IProductSupplierRepository : IBaseRepository<ProductSupplier>
{
    Task<ProductSupplier?> GetByProductAndSupplier(int productId, int supplierId);

    Task<ProductSupplier?> GetBySupplierCode(int supplierId, string supplierCode);

    /// <summary>Todos los proveedores de un producto, para comparar costos.</summary>
    Task<List<ProductSupplier>> GetByProduct(int productId);

    /// <summary>Todos los productos de un proveedor, activos o no. Lo usa la importación.</summary>
    Task<List<ProductSupplier>> GetBySupplier(int supplierId);

    /// <summary>De estos productos, los que ya tienen un proveedor preferido.</summary>
    Task<List<int>> GetProductIdsWithPreferred(List<int> productIds);

    /// <summary>
    /// Proveedores preferidos con costo en dólares, de productos activos cuyo precio se calcula.
    /// </summary>
    Task<List<ProductSupplier>> GetPreferredInDollars();
}
