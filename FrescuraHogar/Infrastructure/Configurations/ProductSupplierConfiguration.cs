using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ProductSupplierConfiguration : IEntityTypeConfiguration<ProductSupplier>
{
    public void Configure(EntityTypeBuilder<ProductSupplier> builder)
    {
        builder.ToTable("ProductSuppliers", table =>
        {
            table.HasCheckConstraint("CK_ProductSuppliers_Cost", "\"Cost\" > 0");
        });

        builder.Property(ps => ps.SupplierCode).HasMaxLength(50);
        builder.Property(ps => ps.Cost).HasPrecision(18, 2);
        builder.Property(ps => ps.Currency).HasConversion<string>().HasMaxLength(3);

        // Un solo costo por proveedor para cada producto.
        builder.HasIndex(ps => new { ps.ProductId, ps.SupplierId }).IsUnique();

        // Cada fila de un Excel del proveedor encuentra un solo producto.
        builder.HasIndex(ps => new { ps.SupplierId, ps.SupplierCode }).IsUnique();

        // Índice único parcial: un solo proveedor preferido por producto.
        builder.HasIndex(ps => ps.ProductId, "IX_ProductSuppliers_Preferred")
            .IsUnique()
            .HasFilter("\"IsPreferred\"");

        builder.HasOne(ps => ps.Product)
            .WithMany(p => p.Suppliers)
            .HasForeignKey(ps => ps.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ps => ps.Supplier)
            .WithMany()
            .HasForeignKey(ps => ps.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
