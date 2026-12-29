using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class LandedCostGastoDetalleConfiguration : IEntityTypeConfiguration<LandedCostGastoDetalle>
{
    public void Configure(EntityTypeBuilder<LandedCostGastoDetalle> builder)
    {
        builder.ToTable("LandedCostGastosDetalles");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Tipo).IsRequired();
        builder.Property(entity => entity.MontoOriginal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Fecha).HasColumnType("date").IsRequired();
        builder.Property(entity => entity.MetodoDistribucion).IsRequired();
        builder.Property(entity => entity.TasaCambioUsada).HasColumnType("decimal(18,6)").IsRequired();
        builder.Property(entity => entity.MontoLocal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();

        builder.HasOne(entity => entity.LandedCostResultado)
            .WithMany(entity => entity.Gastos)
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.LandedCostResultadoId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<GastoImportacion>()
            .WithMany()
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.GastoImportacionId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Moneda)
            .WithMany()
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.MonedaId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
