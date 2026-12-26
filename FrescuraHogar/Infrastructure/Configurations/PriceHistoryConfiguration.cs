using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class PriceHistoryConfiguration : IEntityTypeConfiguration<PriceHistory>
{
    public void Configure(EntityTypeBuilder<PriceHistory> builder)
    {
        builder.ToTable("PriceHistory", table =>
        {
            table.HasCheckConstraint("CK_PriceHistory_NewPrice", "\"NewPrice\" > 0");
        });

        builder.Property(h => h.PriceType).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.PreviousPrice).HasPrecision(18, 2);
        builder.Property(h => h.PreviousCurrency).HasConversion<string>().HasMaxLength(3);
        builder.Property(h => h.NewPrice).HasPrecision(18, 2);
        builder.Property(h => h.Currency).HasConversion<string>().HasMaxLength(3);
        builder.Property(h => h.ExchangeRateUsed).HasPrecision(18, 4);
        builder.Property(h => h.Source).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.Reason).HasMaxLength(500);

        // Acelera la consulta del historial de un producto por fecha.
        builder.HasIndex(h => new { h.ProductId, h.CreatedAt });

        builder.HasOne(h => h.Product)
            .WithMany()
            .HasForeignKey(h => h.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(h => h.ProductSupplier)
            .WithMany()
            .HasForeignKey(h => h.ProductSupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(h => h.User)
            .WithMany()
            .HasForeignKey(h => h.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
