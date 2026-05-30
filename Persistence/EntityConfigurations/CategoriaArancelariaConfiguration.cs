using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Configura el mapeo EF Core de CategoriaArancelaria, incluyendo tabla, columnas, indices y relaciones.
public class CategoriaArancelariaConfiguration : IEntityTypeConfiguration<CategoriaArancelaria>
{
    // Aplica las reglas de mapeo, restricciones y relaciones de la entidad en EF Core.
    public void Configure(EntityTypeBuilder<CategoriaArancelaria> builder)
    {
        builder.ToTable("CategoriasArancelarias");
        builder.HasKey(entity => entity.Id);
        builder.Ignore(entity => entity.Activa);
        builder.Property(entity => entity.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(entity => entity.Codigo).IsRequired().HasMaxLength(30);
        builder.Property(entity => entity.PorcentajeArancel).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PorcentajeITBIS).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PorcentajeImpuestoSelectivo).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => entity.Codigo).IsUnique();
    }
}
