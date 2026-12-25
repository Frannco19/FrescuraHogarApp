using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class HistorialPrecioConfiguration : IEntityTypeConfiguration<HistorialPrecio>
{
    public void Configure(EntityTypeBuilder<HistorialPrecio> builder)
    {
        builder.ToTable("HistorialPrecios", tabla =>
        {
            tabla.HasCheckConstraint("CK_HistorialPrecios_PrecioNuevo", "\"PrecioNuevo\" > 0");
        });

        builder.Property(h => h.TipoPrecio).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.PrecioAnterior).HasPrecision(18, 2);
        builder.Property(h => h.MonedaAnterior).HasConversion<string>().HasMaxLength(3);
        builder.Property(h => h.PrecioNuevo).HasPrecision(18, 2);
        builder.Property(h => h.Moneda).HasConversion<string>().HasMaxLength(3);
        builder.Property(h => h.CotizacionUsada).HasPrecision(18, 4);
        builder.Property(h => h.Origen).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.Motivo).HasMaxLength(500);

        // Acelera la consulta del historial de un producto por fecha.
        builder.HasIndex(h => new { h.ProductoId, h.FechaCreacion });

        builder.HasOne(h => h.Producto)
            .WithMany()
            .HasForeignKey(h => h.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(h => h.ProductoProveedor)
            .WithMany()
            .HasForeignKey(h => h.ProductoProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(h => h.Usuario)
            .WithMany()
            .HasForeignKey(h => h.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
