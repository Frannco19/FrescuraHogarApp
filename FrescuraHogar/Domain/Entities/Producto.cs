using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities;

public class Producto : AuditableEntity
{
    private readonly List<ProductoProveedor> _proveedores = [];

    public string CodigoInterno { get; private set; } = null!;
    public string? CodigoBarras { get; private set; }
    public string Nombre { get; private set; } = null!;
    public string UnidadMedida { get; private set; } = null!;

    public int CategoriaId { get; private set; }
    public Categoria? Categoria { get; private set; }

    public decimal PrecioVenta { get; private set; }
    public TipoEstrategiaPrecio EstrategiaPrecio { get; private set; } = TipoEstrategiaPrecio.Manual;

    /// <summary>Porcentaje o monto que usa la estrategia. Vale 0 si el precio es manual.</summary>
    public decimal ValorEstrategia { get; private set; }

    /// <summary>Solo cambia con RegistrarEntrada, RegistrarSalida y RegistrarAjuste.</summary>
    public decimal StockActual { get; private set; }

    public decimal StockMinimo { get; private set; }
    public bool TieneStockBajo => StockActual <= StockMinimo;

    public IReadOnlyCollection<ProductoProveedor> Proveedores => _proveedores;

    private Producto()
    {
    }

    public Producto(
        string codigoInterno,
        string nombre,
        int categoriaId,
        string unidadMedida,
        decimal stockMinimo = 0,
        string? codigoBarras = null)
    {
        ActualizarDatos(codigoInterno, nombre, categoriaId, unidadMedida, stockMinimo, codigoBarras);
    }

    public void ActualizarDatos(
        string codigoInterno,
        string nombre,
        int categoriaId,
        string unidadMedida,
        decimal stockMinimo,
        string? codigoBarras)
    {
        // Primero se valida todo, para no dejar el producto a medio cambiar.
        var nuevoCodigo = ValidacionException.TextoObligatorio(codigoInterno, "El código interno");
        var nuevoNombre = ValidacionException.TextoObligatorio(nombre, "El nombre");
        var nuevaUnidad = ValidacionException.TextoObligatorio(unidadMedida, "La unidad de medida");
        var nuevoMinimo = ValidacionException.NoNegativo(stockMinimo, "El stock mínimo");

        CodigoInterno = nuevoCodigo;
        Nombre = nuevoNombre;
        CategoriaId = categoriaId;
        UnidadMedida = nuevaUnidad;
        StockMinimo = nuevoMinimo;

        // Vacío se guarda como null: el código de barras es único, pero opcional.
        CodigoBarras = string.IsNullOrWhiteSpace(codigoBarras) ? null : codigoBarras.Trim();
    }

    public MovimientoStock RegistrarEntrada(
        decimal cantidad, int usuarioId, string? motivo = null, int? proveedorId = null)
    {
        ValidacionException.MayorQueCero(cantidad, "La cantidad");

        StockActual += cantidad;
        return new MovimientoStock(this, TipoMovimiento.Entrada, cantidad, usuarioId, motivo, proveedorId);
    }

    public MovimientoStock RegistrarSalida(decimal cantidad, int usuarioId, string? motivo = null)
    {
        ValidacionException.MayorQueCero(cantidad, "La cantidad");

        if (cantidad > StockActual)
            throw new StockInsuficienteException(Nombre, StockActual, cantidad);

        StockActual -= cantidad;
        return new MovimientoStock(this, TipoMovimiento.Salida, cantidad, usuarioId, motivo);
    }

    /// <summary>Corrige el stock según un recuento físico. El motivo es obligatorio.</summary>
    public MovimientoStock RegistrarAjuste(decimal stockContado, int usuarioId, string motivo)
    {
        ValidacionException.NoNegativo(stockContado, "El stock contado");
        var motivoAjuste = ValidacionException.TextoObligatorio(motivo, "El motivo del ajuste");

        var diferencia = stockContado - StockActual;
        if (diferencia == 0)
            throw new ValidacionException("El stock contado es igual al actual: no hay nada que ajustar.");

        StockActual = stockContado;
        var tipo = diferencia > 0 ? TipoMovimiento.AjustePositivo : TipoMovimiento.AjusteNegativo;
        return new MovimientoStock(this, tipo, Math.Abs(diferencia), usuarioId, motivoAjuste);
    }

    public void DefinirEstrategiaPrecio(TipoEstrategiaPrecio estrategia, decimal valor = 0)
    {
        if (!Enum.IsDefined(estrategia))
            throw new ValidacionException("La estrategia de precio no es válida.");

        ValidacionException.NoNegativo(valor, "El valor de la estrategia");

        EstrategiaPrecio = estrategia;
        ValorEstrategia = estrategia == TipoEstrategiaPrecio.Manual ? 0 : valor;
    }

    /// <summary>Cambia el precio de venta, siempre en pesos.</summary>
    /// <returns>El registro para el historial, o null si el precio no cambió.</returns>
    public HistorialPrecio? ActualizarPrecioVenta(
        decimal nuevoPrecio,
        int usuarioId,
        OrigenCambio origen,
        string? motivo = null,
        decimal? cotizacionUsada = null)
    {
        ValidacionException.MayorQueCero(nuevoPrecio, "El precio de venta");

        if (nuevoPrecio == PrecioVenta)
            return null;

        var historial = HistorialPrecio.DeVenta(
            this, PrecioVenta, nuevoPrecio, usuarioId, origen, motivo, cotizacionUsada);

        PrecioVenta = nuevoPrecio;
        return historial;
    }
}
