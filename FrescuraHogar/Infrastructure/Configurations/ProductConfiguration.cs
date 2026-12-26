using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", table =>
        {
            table.HasCheckConstraint("CK_Products_CurrentStock", "\"CurrentStock\" >= 0");
            table.HasCheckConstraint("CK_Products_MinimumStock", "\"MinimumStock\" >= 0");
            table.HasCheckConstraint("CK_Products_SalePrice", "\"SalePrice\" >= 0");
            table.HasCheckConstraint("CK_Products_StrategyValue", "\"StrategyValue\" >= 0");
        });

        builder.Property(p => p.InternalCode).HasMaxLength(50);
        builder.Property(p => p.Barcode).HasMaxLength(50);
        builder.Property(p => p.Name).HasMaxLength(200);
        builder.Property(p => p.UnitOfMeasure).HasMaxLength(20);
        builder.Property(p => p.SalePrice).HasPrecision(18, 2);
        builder.Property(p => p.PricingStrategy).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.StrategyValue).HasPrecision(18, 2);
        // Tres decimales, para productos que se venden por kilo o por litro.
        builder.Property(p => p.CurrentStock).HasPrecision(12, 3);
        builder.Property(p => p.MinimumStock).HasPrecision(12, 3);

        // xmin es una columna interna de PostgreSQL que cambia con cada UPDATE.
        // Si otro usuario modificó el producto mientras tanto, guardar lanza DbUpdateConcurrencyException.
        builder.Property<uint>("xmin").IsRowVersion();

        builder.HasIndex(p => p.InternalCode).IsUnique();
        // PostgreSQL permite varios NULL en un índice único: sirve para productos sin código de barras.
        builder.HasIndex(p => p.Barcode).IsUnique();
        builder.HasIndex(p => p.Name);

        builder.HasOne(p => p.Category)
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
