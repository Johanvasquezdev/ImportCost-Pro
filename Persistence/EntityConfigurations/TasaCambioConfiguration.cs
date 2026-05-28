using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Configura el mapeo EF Core de TasaCambio, incluyendo tabla, columnas, indices y relaciones.
public class TasaCambioConfiguration : IEntityTypeConfiguration<TasaCambio>
{
    // Aplica las reglas de mapeo, restricciones y relaciones de la entidad en EF Core.
    public void Configure(EntityTypeBuilder<TasaCambio> builder)
    {
        builder.ToTable("TasasCambio");
        builder.HasKey(entity => entity.Id);
        builder.Ignore(entity => entity.Activa);
        builder.Property(entity => entity.Tasa).HasColumnType("decimal(18,6)").IsRequired();
        builder.Property(entity => entity.FechaVigencia).HasColumnType("date").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => new { entity.MonedaOrigenId, entity.MonedaDestinoId, entity.FechaVigencia }).IsUnique();

        builder.HasOne(entity => entity.MonedaOrigen)
            .WithMany(entity => entity.TasasCambioOrigen)
            .HasForeignKey(entity => entity.MonedaOrigenId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.MonedaDestino)
            .WithMany(entity => entity.TasasCambioDestino)
            .HasForeignKey(entity => entity.MonedaDestinoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
