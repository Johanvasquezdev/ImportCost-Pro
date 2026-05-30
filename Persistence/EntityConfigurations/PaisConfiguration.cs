using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Configura el mapeo EF Core de Pais, incluyendo tabla, columnas, indices y relaciones.
public class PaisConfiguration : IEntityTypeConfiguration<Pais>
{
    // Aplica las reglas de mapeo, restricciones y relaciones de la entidad en EF Core.
    public void Configure(EntityTypeBuilder<Pais> builder)
    {
        builder.ToTable("Paises");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Nombre).IsRequired().HasMaxLength(100);
        builder.Property(entity => entity.CodigoISO).IsRequired().HasMaxLength(3);
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => entity.CodigoISO).IsUnique();
    }
}
