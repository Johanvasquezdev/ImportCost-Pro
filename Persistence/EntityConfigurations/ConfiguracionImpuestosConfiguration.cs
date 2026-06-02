using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Configura el mapeo EF Core de ConfiguracionImpuestos, incluyendo tabla, columnas, indices y relaciones.
public class ConfiguracionImpuestosConfiguration : IEntityTypeConfiguration<ConfiguracionImpuestos>
{
    // Aplica las reglas de mapeo, restricciones y relaciones de la entidad en EF Core.
    public void Configure(EntityTypeBuilder<ConfiguracionImpuestos> builder)
    {
        builder.ToTable("ConfiguracionesImpuestos");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.PorcentajeTasaServicioAduanal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PorcentajeITBISDefecto).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PorcentajeArancelDefecto).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.UltimaActualizacion).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => entity.Activo)
            .IsUnique()
            .HasFilter("[Activo] = 1");
    }
}
