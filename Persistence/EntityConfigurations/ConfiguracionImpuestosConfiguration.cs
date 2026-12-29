using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class ConfiguracionImpuestosConfiguration : IEntityTypeConfiguration<ConfiguracionImpuestos>
{
    public void Configure(EntityTypeBuilder<ConfiguracionImpuestos> builder)
    {
        builder.ToTable("ConfiguracionesImpuestos");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.PorcentajeTasaServicioAduanal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PorcentajeITBISDefecto).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PorcentajeArancelDefecto).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.UltimaActualizacion).IsRequired().HasDefaultValueSql("now() at time zone 'utc'");
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => new { entity.WorkspaceId, entity.Activo })
            .IsUnique()
            .HasFilter("\"Activo\" = true");
    }
}
