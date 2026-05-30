using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Configura el mapeo EF Core de Moneda, incluyendo tabla, columnas, indices y relaciones.
public class MonedaConfiguration : IEntityTypeConfiguration<Moneda>
{
    // Aplica las reglas de mapeo, restricciones y relaciones de la entidad en EF Core.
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
        builder.HasIndex(entity => entity.EsMonedaLocal)
            .IsUnique()
            .HasFilter("[EsMonedaLocal] = 1 AND [Activo] = 1");
    }
}
