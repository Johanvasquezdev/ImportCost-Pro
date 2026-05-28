using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Configura el mapeo EF Core de Producto, incluyendo tabla, columnas, indices y relaciones.
public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    // Aplica las reglas de mapeo, restricciones y relaciones de la entidad en EF Core.
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Nombre).IsRequired().HasMaxLength(200);
        builder.Property(entity => entity.Codigo).IsRequired().HasMaxLength(50);
        builder.Property(entity => entity.Descripcion).HasMaxLength(500);
        builder.Property(entity => entity.Peso).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Largo).HasColumnType("decimal(18,2)");
        builder.Property(entity => entity.Ancho).HasColumnType("decimal(18,2)");
        builder.Property(entity => entity.Alto).HasColumnType("decimal(18,2)");
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => entity.Codigo).IsUnique();

        builder.HasOne(entity => entity.CategoriaArancelaria)
            .WithMany(entity => entity.Productos)
            .HasForeignKey(entity => entity.CategoriaArancelariaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Pais)
            .WithMany(entity => entity.Productos)
            .HasForeignKey(entity => entity.PaisId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);
    }
}
