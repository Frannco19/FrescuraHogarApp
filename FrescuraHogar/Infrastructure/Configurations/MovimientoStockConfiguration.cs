using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class MovimientoStockConfiguration : IEntityTypeConfiguration<MovimientoStock>
{
    public void Configure(EntityTypeBuilder<MovimientoStock> builder)
    {
        builder.ToTable("MovimientosStock", tabla =>
        {
            tabla.HasCheckConstraint("CK_MovimientosStock_Cantidad", "\"Cantidad\" > 0");
            tabla.HasCheckConstraint("CK_MovimientosStock_StockResultante", "\"StockResultante\" >= 0");
        });

        builder.Property(m => m.Tipo).HasConversion<string>().HasMaxLength(20);
        builder.Property(m => m.Cantidad).HasPrecision(12, 3);
        builder.Property(m => m.StockResultante).HasPrecision(12, 3);
        builder.Property(m => m.Motivo).HasMaxLength(500);

        // Acelera la consulta de los movimientos de un producto por fecha.
        builder.HasIndex(m => new { m.ProductoId, m.FechaCreacion });

        builder.HasOne(m => m.Producto)
            .WithMany()
            .HasForeignKey(m => m.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Proveedor)
            .WithMany()
            .HasForeignKey(m => m.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Usuario)
            .WithMany()
            .HasForeignKey(m => m.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
