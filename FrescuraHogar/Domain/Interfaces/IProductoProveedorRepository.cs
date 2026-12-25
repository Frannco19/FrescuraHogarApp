using Domain.Entities;

namespace Domain.Interfaces;

public interface IProductoProveedorRepository : IBaseRepository<ProductoProveedor>
{
    Task<ProductoProveedor?> GetByProductoYProveedor(int productoId, int proveedorId);

    /// <summary>Lo usa la importación para encontrar el producto de cada fila.</summary>
    Task<ProductoProveedor?> GetByCodigoProveedor(int proveedorId, string codigoProveedor);

    /// <summary>Todos los proveedores de un producto, para comparar costos.</summary>
    Task<List<ProductoProveedor>> GetByProducto(int productoId);
}
