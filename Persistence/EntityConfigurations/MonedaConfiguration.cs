using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Define la clase MonedaConfiguration y agrupa su comportamiento principal.
public class MonedaConfiguration : IEntityTypeConfiguration<Moneda>
{
    // Ejecuta la operacion Configure y devuelve el resultado correspondiente.
    public void Configure(EntityTypeBuilder<Moneda> builder)
    {
        builder.ToTable("Monedas");
        builder.HasKey(entity => entity.Id);
        builder.Ignore(entity => entity.Activa);
        builder.Property(entity => entity.Nombre).IsRequired().HasMaxLength(100);
        builder.Property(entity => entity.CodigoISO).IsRequired().HasMaxLength(3).IsFixedLength();
        builder.Property(entity => entity.Simbolo).IsRequired().HasMaxLength(10);
        builder.Property(entity => entity.EsMonedaLocal).IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => entity.CodigoISO).IsUnique();
    }
}
