using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Define la clase PaisConfiguration y agrupa su comportamiento principal.
public class PaisConfiguration : IEntityTypeConfiguration<Pais>
{
    // Ejecuta la operacion Configure y devuelve el resultado correspondiente.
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
