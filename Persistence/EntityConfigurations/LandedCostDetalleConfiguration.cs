using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Define la clase LandedCostDetalleConfiguration y agrupa su comportamiento principal.
public class LandedCostDetalleConfiguration : IEntityTypeConfiguration<LandedCostDetalle>
{
    // Ejecuta la operacion Configure y devuelve el resultado correspondiente.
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
        builder.Property(entity => entity.Activo).IsRequired();

        builder.HasOne(entity => entity.LandedCostResultado)
            .WithMany(entity => entity.Detalles)
            .HasForeignKey(entity => entity.LandedCostResultadoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Producto)
            .WithMany()
            .HasForeignKey(entity => entity.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
