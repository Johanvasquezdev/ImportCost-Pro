using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Define la clase LandedCostResultadoConfiguration y agrupa su comportamiento principal.
public class LandedCostResultadoConfiguration : IEntityTypeConfiguration<LandedCostResultado>
{
    // Ejecuta la operacion Configure y devuelve el resultado correspondiente.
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
        builder.Property(entity => entity.Activo).IsRequired();

        builder.HasOne(entity => entity.OrdenImportacion)
            .WithOne(entity => entity.LandedCostResultado)
            .HasForeignKey<LandedCostResultado>(entity => entity.OrdenImportacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.MonedaLocal)
            .WithMany()
            .HasForeignKey(entity => entity.MonedaLocalId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
