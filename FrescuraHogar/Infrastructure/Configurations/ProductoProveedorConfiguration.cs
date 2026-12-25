using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ProductoProveedorConfiguration : IEntityTypeConfiguration<ProductoProveedor>
{
    public void Configure(EntityTypeBuilder<ProductoProveedor> builder)
    {
        builder.ToTable("ProductoProveedor", tabla =>
        {
            tabla.HasCheckConstraint("CK_ProductoProveedor_PrecioCosto", "\"PrecioCosto\" > 0");
        });

        builder.Property(pp => pp.CodigoProveedor).HasMaxLength(50);
        builder.Property(pp => pp.PrecioCosto).HasPrecision(18, 2);
        builder.Property(pp => pp.Moneda).HasConversion<string>().HasMaxLength(3);

        // Un solo costo por proveedor para cada producto.
        builder.HasIndex(pp => new { pp.ProductoId, pp.ProveedorId }).IsUnique();

        // Cada fila de un Excel del proveedor encuentra un solo producto.
        builder.HasIndex(pp => new { pp.ProveedorId, pp.CodigoProveedor }).IsUnique();

        // Índice único parcial: un solo proveedor preferido por producto.
        builder.HasIndex(pp => pp.ProductoId, "IX_ProductoProveedor_Preferido")
            .IsUnique()
            .HasFilter("\"EsPreferido\"");

        builder.HasOne(pp => pp.Producto)
            .WithMany(p => p.Proveedores)
            .HasForeignKey(pp => pp.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(pp => pp.Proveedor)
            .WithMany()
            .HasForeignKey(pp => pp.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
