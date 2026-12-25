using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Tests.Entities;

public class ProductoTests
{
    private const int UsuarioId = 1;

    private static Producto CrearProducto(decimal stockInicial = 0)
    {
        var producto = new Producto("LAV-001", "Lavandina 1L", categoriaId: 1, unidadMedida: "unidad", stockMinimo: 5);

        if (stockInicial > 0)
            producto.RegistrarEntrada(stockInicial, UsuarioId);

        return producto;
    }

    [Fact]
    public void RegistrarSalida_ConMasCantidadQueStock_LanzaExcepcionYNoCambiaElStock()
    {
        var producto = CrearProducto(stockInicial: 10);

        var error = Assert.Throws<StockInsuficienteException>(() => producto.RegistrarSalida(11, UsuarioId));

        Assert.Equal(10, error.StockDisponible);
        Assert.Equal(11, error.CantidadSolicitada);
        Assert.Equal(10, producto.StockActual);
    }

    [Fact]
    public void RegistrarSalida_DeTodoElStock_LoDejaEnCero()
    {
        var producto = CrearProducto(stockInicial: 10);

        var movimiento = producto.RegistrarSalida(10, UsuarioId, "Venta");

        Assert.Equal(0, producto.StockActual);
        Assert.Equal(TipoMovimiento.Salida, movimiento.Tipo);
        Assert.Equal(10, movimiento.Cantidad);
        Assert.Equal(0, movimiento.StockResultante);
        Assert.Equal(UsuarioId, movimiento.UsuarioId);
    }

    [Fact]
    public void RegistrarEntrada_SumaStockYGuardaElProveedor()
    {
        var producto = CrearProducto(stockInicial: 10);

        var movimiento = producto.RegistrarEntrada(2.5m, UsuarioId, proveedorId: 7);

        Assert.Equal(12.5m, producto.StockActual);
        Assert.Equal(12.5m, movimiento.StockResultante);
        Assert.Equal(7, movimiento.ProveedorId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Movimientos_ConCantidadNoPositiva_LanzanExcepcion(int cantidad)
    {
        var producto = CrearProducto(stockInicial: 10);

        Assert.Throws<ValidacionException>(() => producto.RegistrarEntrada(cantidad, UsuarioId));
        Assert.Throws<ValidacionException>(() => producto.RegistrarSalida(cantidad, UsuarioId));
        Assert.Equal(10, producto.StockActual);
    }

    [Theory]
    [InlineData(12, TipoMovimiento.AjustePositivo, 2)]
    [InlineData(7, TipoMovimiento.AjusteNegativo, 3)]
    public void RegistrarAjuste_DejaElStockContado(int contado, TipoMovimiento tipoEsperado, int cantidadEsperada)
    {
        var producto = CrearProducto(stockInicial: 10);

        var movimiento = producto.RegistrarAjuste(contado, UsuarioId, "Recuento");

        Assert.Equal(contado, producto.StockActual);
        Assert.Equal(tipoEsperado, movimiento.Tipo);
        Assert.Equal(cantidadEsperada, movimiento.Cantidad);
    }

    [Fact]
    public void RegistrarAjuste_SinMotivo_LanzaExcepcionYNoCambiaElStock()
    {
        var producto = CrearProducto(stockInicial: 10);

        Assert.Throws<ValidacionException>(() => producto.RegistrarAjuste(8, UsuarioId, " "));
        Assert.Equal(10, producto.StockActual);
    }

    [Fact]
    public void ActualizarPrecioVenta_CambiaElPrecioYDevuelveElHistorial()
    {
        var producto = CrearProducto();
        producto.ActualizarPrecioVenta(1000, UsuarioId, OrigenCambio.Manual);

        var historial = producto.ActualizarPrecioVenta(1200, UsuarioId, OrigenCambio.Manual, "Aumento");

        Assert.NotNull(historial);
        Assert.Equal(1200, producto.PrecioVenta);
        Assert.Equal(1000, historial.PrecioAnterior);
        Assert.Equal(1200, historial.PrecioNuevo);
        Assert.Equal(TipoPrecio.Venta, historial.TipoPrecio);
        Assert.Null(historial.ProductoProveedorId);
    }
}
