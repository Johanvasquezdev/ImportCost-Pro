using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class MonedaConfiguration : IEntityTypeConfiguration<Moneda>
{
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
        builder.HasIndex(entity => new { entity.WorkspaceId, entity.CodigoISO }).IsUnique();
        builder.HasIndex(entity => new { entity.WorkspaceId, entity.EsMonedaLocal })
            .IsUnique()
            .HasFilter("\"EsMonedaLocal\" = true AND \"Activo\" = true");
    }
}
