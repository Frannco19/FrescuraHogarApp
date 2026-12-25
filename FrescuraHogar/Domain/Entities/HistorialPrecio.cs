using Domain.Enums;

namespace Domain.Entities;

/// <summary>Registro inmutable de un cambio de precio. Solo lo crean Producto y ProductoProveedor.</summary>
public class HistorialPrecio : BaseEntity
{
    public int ProductoId { get; private set; }
    public Producto? Producto { get; private set; }

    /// <summary>Vacío cuando cambió el precio de venta.</summary>
    public int? ProductoProveedorId { get; private set; }
    public ProductoProveedor? ProductoProveedor { get; private set; }

    public int UsuarioId { get; private set; }
    public Usuario? Usuario { get; private set; }

    public TipoPrecio TipoPrecio { get; private set; }
    public decimal PrecioAnterior { get; private set; }
    public Moneda MonedaAnterior { get; private set; }
    public decimal PrecioNuevo { get; private set; }
    public Moneda Moneda { get; private set; }

    /// <summary>Cotización del dólar aplicada, si hubo conversión.</summary>
    public decimal? CotizacionUsada { get; private set; }

    public OrigenCambio Origen { get; private set; }
    public string? Motivo { get; private set; }

    private HistorialPrecio()
    {
    }

    internal static HistorialPrecio DeCosto(
        ProductoProveedor productoProveedor,
        decimal precioAnterior,
        Moneda monedaAnterior,
        decimal precioNuevo,
        Moneda monedaNueva,
        int usuarioId,
        OrigenCambio origen,
        string? motivo)
    {
        return new HistorialPrecio
        {
            ProductoId = productoProveedor.ProductoId,
            Producto = productoProveedor.Producto,
            ProductoProveedorId = productoProveedor.Id,
            ProductoProveedor = productoProveedor,
            TipoPrecio = TipoPrecio.Costo,
            PrecioAnterior = precioAnterior,
            MonedaAnterior = monedaAnterior,
            PrecioNuevo = precioNuevo,
            Moneda = monedaNueva,
            UsuarioId = usuarioId,
            Origen = origen,
            Motivo = motivo?.Trim()
        };
    }

    internal static HistorialPrecio DeVenta(
        Producto producto,
        decimal precioAnterior,
        decimal precioNuevo,
        int usuarioId,
        OrigenCambio origen,
        string? motivo,
        decimal? cotizacionUsada)
    {
        return new HistorialPrecio
        {
            ProductoId = producto.Id,
            Producto = producto,
            TipoPrecio = TipoPrecio.Venta,
            PrecioAnterior = precioAnterior,
            MonedaAnterior = Moneda.ARS,
            PrecioNuevo = precioNuevo,
            Moneda = Moneda.ARS,
            CotizacionUsada = cotizacionUsada,
            UsuarioId = usuarioId,
            Origen = origen,
            Motivo = motivo?.Trim()
        };
    }
}
