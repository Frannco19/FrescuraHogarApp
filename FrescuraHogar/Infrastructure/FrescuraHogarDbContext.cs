using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class FrescuraHogarDbContext : DbContext
{
    public FrescuraHogarDbContext(DbContextOptions<FrescuraHogarDbContext> options) : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<ProductoProveedor> ProductoProveedor => Set<ProductoProveedor>();
    public DbSet<HistorialPrecio> HistorialPrecios => Set<HistorialPrecio>();
    public DbSet<MovimientoStock> MovimientosStock => Set<MovimientoStock>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica todas las clases de la carpeta Configurations.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FrescuraHogarDbContext).Assembly);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ActualizarFechaModificacion();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ActualizarFechaModificacion();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ActualizarFechaModificacion()
    {
        foreach (var entrada in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entrada.State == EntityState.Modified)
                entrada.Property(entidad => entidad.FechaModificacion).CurrentValue = DateTime.UtcNow;
        }
    }
}
