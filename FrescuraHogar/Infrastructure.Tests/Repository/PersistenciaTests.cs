using Domain.Entities;
using Domain.Enums;
using Infrastructure.Repository;
using Infrastructure.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Tests.Repository;

public class PersistenciaTests : IClassFixture<PostgreSqlFixture>
{
    private readonly PostgreSqlFixture _fixture;

    public PersistenciaTests(PostgreSqlFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Migracion_CreaLasSieteTablas()
    {
        await using var db = _fixture.CrearDbContext();

        var tablas = await db.Database
            .SqlQuery<string>($"SELECT tablename::text AS \"Value\" FROM pg_tables WHERE schemaname = 'public'")
            .ToListAsync();

        string[] esperadas =
        [
            "Categorias", "HistorialPrecios", "MovimientosStock", "ProductoProveedor",
            "Productos", "Proveedores", "Usuarios"
        ];
        Assert.Equal(esperadas, tablas.Where(t => !t.StartsWith("__")).Order());
        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task UnitOfWork_GuardaElStockYSuMovimientoJuntos()
    {
        await using var db = _fixture.CrearDbContext();
        var usuario = await DatosDePrueba.CrearUsuario(db);
        var producto = await DatosDePrueba.CrearProducto(db, stock: 10);

        new MovimientoStockRepository(db).Add(producto.RegistrarSalida(2.5m, usuario.Id, "Venta"));
        await new UnitOfWork(db).SaveChangesAsync();

        await using var otroDb = _fixture.CrearDbContext();
        var guardado = await new ProductoRepository(otroDb).Get(producto.Id);
        var movimientos = await new MovimientoStockRepository(otroDb).GetByProducto(producto.Id);

        Assert.Equal(7.5m, guardado!.StockActual);
        Assert.NotNull(guardado.FechaModificacion);
        Assert.Equal(2, movimientos.Count);
        Assert.Equal(7.5m, movimientos[0].StockResultante);
        Assert.Equal(usuario.NombreUsuario, movimientos[0].Usuario!.NombreUsuario);
    }

    [Fact]
    public async Task DosVentasSimultaneas_LaSegundaFallaYNoPisaElStock()
    {
        await using var db = _fixture.CrearDbContext();
        var usuario = await DatosDePrueba.CrearUsuario(db);
        var producto = await DatosDePrueba.CrearProducto(db, stock: 10);

        await using var dbCaja1 = _fixture.CrearDbContext();
        await using var dbCaja2 = _fixture.CrearDbContext();
        var enCaja1 = await dbCaja1.Productos.SingleAsync(p => p.Id == producto.Id);
        var enCaja2 = await dbCaja2.Productos.SingleAsync(p => p.Id == producto.Id);

        dbCaja1.Add(enCaja1.RegistrarSalida(3, usuario.Id));
        dbCaja2.Add(enCaja2.RegistrarSalida(4, usuario.Id));

        await dbCaja1.SaveChangesAsync();
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => dbCaja2.SaveChangesAsync());

        // Tampoco quedó el movimiento de la venta que falló: solo la entrada y la primera salida.
        await using var dbFinal = _fixture.CrearDbContext();
        Assert.Equal(7, (await dbFinal.Productos.SingleAsync(p => p.Id == producto.Id)).StockActual);
        Assert.Equal(2, await dbFinal.MovimientosStock.CountAsync(m => m.ProductoId == producto.Id));
    }

    [Fact]
    public async Task LaBase_RechazaStockNegativo()
    {
        await using var db = _fixture.CrearDbContext();
        var producto = await DatosDePrueba.CrearProducto(db);

        // Se saltea el dominio a propósito, para probar la restricción de PostgreSQL.
        var error = await Assert.ThrowsAsync<PostgresException>(() =>
            db.Database.ExecuteSqlAsync($"UPDATE \"Productos\" SET \"StockActual\" = -1 WHERE \"Id\" = {producto.Id}"));

        Assert.Equal("CK_Productos_StockActual", error.ConstraintName);
    }

    [Fact]
    public async Task ProductoProveedor_NoSePuedeRepetir()
    {
        await using var db = _fixture.CrearDbContext();
        var producto = await DatosDePrueba.CrearProducto(db);
        var proveedor = await DatosDePrueba.CrearProveedor(db);

        db.Add(new ProductoProveedor(producto.Id, proveedor.Id, "A-1", 100, Moneda.ARS));
        db.Add(new ProductoProveedor(producto.Id, proveedor.Id, "A-2", 120, Moneda.ARS));

        await AssertViolaIndice(db, "IX_ProductoProveedor_ProductoId_ProveedorId");
    }

    [Fact]
    public async Task ProductoProveedor_SoloUnoPuedeSerPreferido()
    {
        await using var db = _fixture.CrearDbContext();
        var producto = await DatosDePrueba.CrearProducto(db);

        for (var i = 0; i < 2; i++)
        {
            var proveedor = await DatosDePrueba.CrearProveedor(db);
            var productoProveedor = new ProductoProveedor(producto.Id, proveedor.Id, "A-1", 100, Moneda.ARS);
            productoProveedor.MarcarComoPreferido();
            db.Add(productoProveedor);
        }

        await AssertViolaIndice(db, "IX_ProductoProveedor_Preferido");
    }

    [Fact]
    public async Task CambioDeCosto_GuardaElHistorialConAmbasMonedas()
    {
        await using var db = _fixture.CrearDbContext();
        var usuario = await DatosDePrueba.CrearUsuario(db);
        var producto = await DatosDePrueba.CrearProducto(db);
        var proveedor = await DatosDePrueba.CrearProveedor(db);
        var productoProveedor = new ProductoProveedor(producto.Id, proveedor.Id, "A-1", 500, Moneda.ARS);
        db.Add(productoProveedor);
        await db.SaveChangesAsync();

        var cambio = productoProveedor.ActualizarCosto(2.35m, Moneda.USD, usuario.Id, OrigenCambio.Manual);
        new HistorialPrecioRepository(db).Add(cambio!);
        await db.SaveChangesAsync();

        await using var otroDb = _fixture.CrearDbContext();
        var historial = Assert.Single(await new HistorialPrecioRepository(otroDb).GetByProducto(producto.Id));
        Assert.Equal((500m, Moneda.ARS), (historial.PrecioAnterior, historial.MonedaAnterior));
        Assert.Equal((2.35m, Moneda.USD), (historial.PrecioNuevo, historial.Moneda));
        Assert.Equal(productoProveedor.Id, historial.ProductoProveedorId);
    }

    [Fact]
    public async Task Buscar_FiltraPorTextoYPagina()
    {
        await using var db = _fixture.CrearDbContext();
        await DatosDePrueba.CrearProducto(db, "Trapo 100% algodón A");
        await DatosDePrueba.CrearProducto(db, "Trapo 100% algodón B");
        await DatosDePrueba.CrearProducto(db, "Trapo 100 fibras");
        var inactivo = await DatosDePrueba.CrearProducto(db, "Trapo 100% algodón C");
        inactivo.Desactivar();
        await db.SaveChangesAsync();

        var (items, total) = await new ProductoRepository(db).Buscar(null, "trapo 100%", pagina: 2, tamanioPagina: 1);

        Assert.Equal(2, total);
        Assert.Equal("Trapo 100% algodón B", Assert.Single(items).Nombre);
    }

    [Fact]
    public async Task Usuarios_BuscaPorEmailYDetectaSiHayAdminActivo()
    {
        await using var db = _fixture.CrearDbContext();
        var repository = new UsuarioRepository(db);
        await DatosDePrueba.CrearUsuario(db);
        Assert.False(await repository.ExisteAdminActivo());

        var admin = new Usuario("Jefe", "jefe@test.com", "hash", Rol.Admin);
        repository.Add(admin);
        await db.SaveChangesAsync();
        Assert.True(await repository.ExisteAdminActivo());
        Assert.Equal(admin.Id, (await repository.GetByEmail(" JEFE@test.com "))?.Id);

        admin.Desactivar();
        await db.SaveChangesAsync();
        Assert.False(await repository.ExisteAdminActivo());
    }

    private static async Task AssertViolaIndice(FrescuraHogarDbContext db, string indice)
    {
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(indice, Assert.IsType<PostgresException>(error.InnerException).ConstraintName);
    }
}
