using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos", tabla =>
        {
            tabla.HasCheckConstraint("CK_Productos_StockActual", "\"StockActual\" >= 0");
            tabla.HasCheckConstraint("CK_Productos_StockMinimo", "\"StockMinimo\" >= 0");
            tabla.HasCheckConstraint("CK_Productos_PrecioVenta", "\"PrecioVenta\" >= 0");
            tabla.HasCheckConstraint("CK_Productos_ValorEstrategia", "\"ValorEstrategia\" >= 0");
        });

        builder.Property(p => p.CodigoInterno).HasMaxLength(50);
        builder.Property(p => p.CodigoBarras).HasMaxLength(50);
        builder.Property(p => p.Nombre).HasMaxLength(200);
        builder.Property(p => p.UnidadMedida).HasMaxLength(20);
        builder.Property(p => p.PrecioVenta).HasPrecision(18, 2);
        builder.Property(p => p.EstrategiaPrecio).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.ValorEstrategia).HasPrecision(18, 2);
        // Tres decimales, para productos que se venden por kilo o por litro.
        builder.Property(p => p.StockActual).HasPrecision(12, 3);
        builder.Property(p => p.StockMinimo).HasPrecision(12, 3);

        // xmin es una columna interna de PostgreSQL que cambia con cada UPDATE.
        // Si otro usuario modificó el producto mientras tanto, guardar lanza DbUpdateConcurrencyException.
        builder.Property<uint>("xmin").IsRowVersion();

        builder.HasIndex(p => p.CodigoInterno).IsUnique();
        // PostgreSQL permite varios NULL en un índice único: sirve para productos sin código de barras.
        builder.HasIndex(p => p.CodigoBarras).IsUnique();
        builder.HasIndex(p => p.Nombre);

        builder.HasOne(p => p.Categoria)
            .WithMany()
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
