using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Tests.Entities;

public class ProductoProveedorTests
{
    private const int UsuarioId = 1;

    private static ProductoProveedor CrearProductoProveedor() =>
        new(productoId: 3, proveedorId: 7, "A-100", precioCosto: 500, Moneda.ARS);

    [Fact]
    public void ActualizarCosto_CambiaElCostoYDevuelveElHistorial()
    {
        var productoProveedor = CrearProductoProveedor();

        var historial = productoProveedor.ActualizarCosto(2, Moneda.USD, UsuarioId, OrigenCambio.Importacion);

        Assert.NotNull(historial);
        Assert.Equal(2, productoProveedor.PrecioCosto);
        Assert.Equal(Moneda.USD, productoProveedor.Moneda);
        Assert.Equal(TipoPrecio.Costo, historial.TipoPrecio);
        Assert.Equal(3, historial.ProductoId);
        Assert.Equal(500, historial.PrecioAnterior);
        Assert.Equal(Moneda.ARS, historial.MonedaAnterior);
        Assert.Equal(2, historial.PrecioNuevo);
        Assert.Equal(Moneda.USD, historial.Moneda);
    }

    [Fact]
    public void ActualizarCosto_ConElMismoValor_NoGeneraHistorial()
    {
        var productoProveedor = CrearProductoProveedor();

        Assert.Null(productoProveedor.ActualizarCosto(500, Moneda.ARS, UsuarioId, OrigenCambio.Manual));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void ActualizarCosto_ConValorNoPositivo_LanzaExcepcionYNoCambiaElCosto(int costo)
    {
        var productoProveedor = CrearProductoProveedor();

        Assert.Throws<ValidacionException>(
            () => productoProveedor.ActualizarCosto(costo, Moneda.ARS, UsuarioId, OrigenCambio.Manual));
        Assert.Equal(500, productoProveedor.PrecioCosto);
    }
}
