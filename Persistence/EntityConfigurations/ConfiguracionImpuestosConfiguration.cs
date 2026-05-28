using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Define la clase ConfiguracionImpuestosConfiguration y agrupa su comportamiento principal.
public class ConfiguracionImpuestosConfiguration : IEntityTypeConfiguration<ConfiguracionImpuestos>
{
    // Ejecuta la operacion Configure y devuelve el resultado correspondiente.
    public void Configure(EntityTypeBuilder<ConfiguracionImpuestos> builder)
    {
        builder.ToTable("ConfiguracionesImpuestos");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.PorcentajeTasaServicioAduanal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PorcentajeITBISDefecto).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PorcentajeArancelDefecto).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();
    }
}
