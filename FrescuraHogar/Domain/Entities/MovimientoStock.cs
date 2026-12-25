using Domain.Enums;

namespace Domain.Entities;

/// <summary>Registro inmutable de un cambio de stock. Solo lo crea Producto.</summary>
public class MovimientoStock : BaseEntity
{
    public int ProductoId { get; private set; }
    public Producto? Producto { get; private set; }

    public int UsuarioId { get; private set; }
    public Usuario? Usuario { get; private set; }

    /// <summary>Proveedor que entregó la mercadería, si se conoce.</summary>
    public int? ProveedorId { get; private set; }
    public Proveedor? Proveedor { get; private set; }

    public TipoMovimiento Tipo { get; private set; }

    /// <summary>Siempre positiva: el sentido lo indica Tipo.</summary>
    public decimal Cantidad { get; private set; }

    /// <summary>Stock que quedó después del movimiento.</summary>
    public decimal StockResultante { get; private set; }

    public string? Motivo { get; private set; }

    private MovimientoStock()
    {
    }

    internal MovimientoStock(
        Producto producto,
        TipoMovimiento tipo,
        decimal cantidad,
        int usuarioId,
        string? motivo,
        int? proveedorId = null)
    {
        ProductoId = producto.Id;
        Producto = producto;
        Tipo = tipo;
        Cantidad = cantidad;
        StockResultante = producto.StockActual;
        UsuarioId = usuarioId;
        Motivo = motivo?.Trim();
        ProveedorId = proveedorId;
    }
}
