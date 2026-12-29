using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class LandedCostDetalleConfiguration : IEntityTypeConfiguration<LandedCostDetalle>
{
    public void Configure(EntityTypeBuilder<LandedCostDetalle> builder)
    {
        builder.ToTable("LandedCostDetalles");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Cantidad).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PrecioUnitarioFOB).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.FOBLocal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.FleteAsignado).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.SeguroAsignado).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.CIF).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Arancel).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.ImpuestoSelectivo).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.TasaServicioAduanal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.ITBIS).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.GastosLocalesAsignados).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.CostoTotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.CostoUnitario).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PrecioSugerido).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.MargenDeseado).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PorcentajeArancelAplicado).HasColumnType("decimal(18,4)").IsRequired();
        builder.Property(entity => entity.PorcentajeITBISAplicado).HasColumnType("decimal(18,4)").IsRequired();
        builder.Property(entity => entity.PorcentajeImpuestoSelectivoAplicado).HasColumnType("decimal(18,4)").IsRequired();
        builder.Property(entity => entity.PorcentajeTasaServicioAduanalAplicado).HasColumnType("decimal(18,4)").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();

        builder.HasOne(entity => entity.LandedCostResultado)
            .WithMany(entity => entity.Detalles)
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.LandedCostResultadoId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Producto)
            .WithMany(entity => entity.LandedCostDetalles)
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.ProductoId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
