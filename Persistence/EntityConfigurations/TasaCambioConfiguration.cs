using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class TasaCambioConfiguration : IEntityTypeConfiguration<TasaCambio>
{
    public void Configure(EntityTypeBuilder<TasaCambio> builder)
    {
        builder.ToTable("TasasCambio");
        builder.HasKey(entity => entity.Id);
        builder.Ignore(entity => entity.Activa);
        builder.Property(entity => entity.Tasa).HasColumnType("decimal(18,6)").IsRequired();
        builder.Property(entity => entity.FechaVigencia).HasColumnType("date").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => new { entity.WorkspaceId, entity.MonedaOrigenId, entity.MonedaDestinoId, entity.FechaVigencia }).IsUnique();

        builder.HasOne(entity => entity.MonedaOrigen)
            .WithMany(entity => entity.TasasCambioOrigen)
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.MonedaOrigenId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.MonedaDestino)
            .WithMany(entity => entity.TasasCambioDestino)
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.MonedaDestinoId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
