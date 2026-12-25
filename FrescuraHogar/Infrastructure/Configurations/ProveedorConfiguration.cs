using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ProveedorConfiguration : IEntityTypeConfiguration<Proveedor>
{
    public void Configure(EntityTypeBuilder<Proveedor> builder)
    {
        builder.ToTable("Proveedores");

        builder.Property(p => p.RazonSocial).HasMaxLength(200);
        builder.Property(p => p.Cuit).HasMaxLength(11);
        builder.Property(p => p.Email).HasMaxLength(200);
        builder.Property(p => p.Telefono).HasMaxLength(50);

        builder.HasIndex(p => p.Cuit).IsUnique();
    }
}
