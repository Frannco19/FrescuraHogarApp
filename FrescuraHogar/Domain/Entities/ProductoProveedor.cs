using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities;

/// <summary>Costo, moneda y código con los que un proveedor vende un producto.</summary>
public class ProductoProveedor : AuditableEntity
{
    public int ProductoId { get; private set; }
    public Producto? Producto { get; private set; }

    public int ProveedorId { get; private set; }
    public Proveedor? Proveedor { get; private set; }

    public string CodigoProveedor { get; private set; } = null!;

    /// <summary>Solo cambia con ActualizarCosto.</summary>
    public decimal PrecioCosto { get; private set; }

    public Moneda Moneda { get; private set; }

    /// <summary>Su costo es la base para calcular el precio de venta.</summary>
    public bool EsPreferido { get; private set; }

    private ProductoProveedor()
    {
    }

    public ProductoProveedor(
        int productoId, int proveedorId, string codigoProveedor, decimal precioCosto, Moneda moneda)
    {
        ProductoId = productoId;
        ProveedorId = proveedorId;
        CambiarCodigoProveedor(codigoProveedor);
        PrecioCosto = ValidacionException.MayorQueCero(precioCosto, "El costo");
        Moneda = ValidarMoneda(moneda);
    }

    /// <returns>El registro para el historial, o null si no cambió ni el costo ni la moneda.</returns>
    public HistorialPrecio? ActualizarCosto(
        decimal nuevoCosto, Moneda nuevaMoneda, int usuarioId, OrigenCambio origen, string? motivo = null)
    {
        ValidacionException.MayorQueCero(nuevoCosto, "El costo");
        ValidarMoneda(nuevaMoneda);

        if (nuevoCosto == PrecioCosto && nuevaMoneda == Moneda)
            return null;

        var historial = HistorialPrecio.DeCosto(
            this, PrecioCosto, Moneda, nuevoCosto, nuevaMoneda, usuarioId, origen, motivo);

        PrecioCosto = nuevoCosto;
        Moneda = nuevaMoneda;
        return historial;
    }

    public void CambiarCodigoProveedor(string codigoProveedor)
    {
        CodigoProveedor = ValidacionException.TextoObligatorio(codigoProveedor, "El código del proveedor");
    }

    public void MarcarComoPreferido() => EsPreferido = true;

    public void QuitarPreferencia() => EsPreferido = false;

    private static Moneda ValidarMoneda(Moneda moneda)
    {
        if (!Enum.IsDefined(moneda))
            throw new ValidacionException("La moneda no es válida.");

        return moneda;
    }
}
