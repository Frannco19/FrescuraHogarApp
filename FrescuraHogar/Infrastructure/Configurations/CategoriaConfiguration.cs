using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");

        builder.Property(c => c.Nombre).HasMaxLength(100);
        builder.Property(c => c.Descripcion).HasMaxLength(500);

        builder.HasIndex(c => c.Nombre).IsUnique();
    }
}
