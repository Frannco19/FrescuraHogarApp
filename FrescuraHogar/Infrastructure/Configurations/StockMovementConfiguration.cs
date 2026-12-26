using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements", table =>
        {
            table.HasCheckConstraint("CK_StockMovements_Quantity", "\"Quantity\" > 0");
            table.HasCheckConstraint("CK_StockMovements_ResultingStock", "\"ResultingStock\" >= 0");
        });

        builder.Property(m => m.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(m => m.Quantity).HasPrecision(12, 3);
        builder.Property(m => m.ResultingStock).HasPrecision(12, 3);
        builder.Property(m => m.Reason).HasMaxLength(500);

        // Acelera la consulta de los movimientos de un producto por fecha.
        builder.HasIndex(m => new { m.ProductId, m.CreatedAt });

        builder.HasOne(m => m.Product)
            .WithMany()
            .HasForeignKey(m => m.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Supplier)
            .WithMany()
            .HasForeignKey(m => m.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.User)
            .WithMany()
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
