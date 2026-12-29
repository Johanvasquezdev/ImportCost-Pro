using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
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
        builder.HasIndex(entity => new { entity.WorkspaceId, entity.Codigo }).IsUnique();

        builder.HasOne(entity => entity.CategoriaArancelaria)
            .WithMany(entity => entity.Productos)
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.CategoriaArancelariaId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Pais)
            .WithMany(entity => entity.Productos)
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.PaisId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);
    }
}
