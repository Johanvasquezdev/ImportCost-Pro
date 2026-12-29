using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class LandedCostResultadoConfiguration : IEntityTypeConfiguration<LandedCostResultado>
{
    public void Configure(EntityTypeBuilder<LandedCostResultado> builder)
    {
        builder.ToTable("LandedCostResultados");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.FOBTotalLocal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.FleteTotalLocal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.SeguroTotalLocal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.ArancelTotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.ImpuestoSelectivoTotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.TasaServicioAduanalTotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.ITBISTotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.GastosLocalesTotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.CostoTotalImportacion).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.TasaCambioOrdenUsada).HasColumnType("decimal(18,6)").IsRequired();
        builder.Property(entity => entity.PorcentajeTasaServicioAduanalAplicado).HasColumnType("decimal(18,4)").IsRequired();
        builder.Property(entity => entity.PorcentajeITBISAplicado).HasColumnType("decimal(18,4)").IsRequired();
        builder.Property(entity => entity.PorcentajeArancelDefectoAplicado).HasColumnType("decimal(18,4)").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();

        builder.HasOne(entity => entity.OrdenImportacion)
            .WithOne(entity => entity.LandedCostResultado)
            .HasForeignKey<LandedCostResultado>(entity => new { entity.WorkspaceId, entity.OrdenImportacionId })
            .HasPrincipalKey<OrdenImportacion>(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.MonedaLocal)
            .WithMany()
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.MonedaLocalId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
