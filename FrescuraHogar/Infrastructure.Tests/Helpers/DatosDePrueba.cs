using Domain.Entities;
using Domain.Enums;
using Infrastructure;

namespace Infrastructure.Tests.Helpers;

/// <summary>Crea registros con datos únicos, para que los tests no choquen entre sí.</summary>
public static class DatosDePrueba
{
    private static int _contador;

    private static int Siguiente() => Interlocked.Increment(ref _contador);

    public static async Task<Usuario> CrearUsuario(FrescuraHogarDbContext dbContext)
    {
        var n = Siguiente();
        var usuario = new Usuario($"usuario{n}", $"usuario{n}@test.com", "hash", Rol.Empleado);
        dbContext.Add(usuario);
        await dbContext.SaveChangesAsync();
        return usuario;
    }

    public static async Task<Producto> CrearProducto(
        FrescuraHogarDbContext dbContext, string nombre = "Lavandina 1L", decimal stock = 0)
    {
        var n = Siguiente();
        var categoria = new Categoria($"Categoría {n}");
        dbContext.Add(categoria);
        await dbContext.SaveChangesAsync();

        var producto = new Producto($"COD-{n}", nombre, categoria.Id, "unidad");
        dbContext.Add(producto);

        if (stock > 0)
        {
            var usuario = await CrearUsuario(dbContext);
            dbContext.Add(producto.RegistrarEntrada(stock, usuario.Id));
        }

        await dbContext.SaveChangesAsync();
        return producto;
    }

    public static async Task<Proveedor> CrearProveedor(FrescuraHogarDbContext dbContext)
    {
        var n = Siguiente();
        var proveedor = new Proveedor($"Mayorista {n}", $"30{n:D9}");
        dbContext.Add(proveedor);
        await dbContext.SaveChangesAsync();
        return proveedor;
    }
}
