using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Configura el mapeo EF Core de GastoImportacion, incluyendo tabla, columnas, indices y relaciones.
public class GastoImportacionConfiguration : IEntityTypeConfiguration<GastoImportacion>
{
    // Aplica las reglas de mapeo, restricciones y relaciones de la entidad en EF Core.
    public void Configure(EntityTypeBuilder<GastoImportacion> builder)
    {
        builder.ToTable("GastosImportacion");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Monto).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Fecha).HasColumnType("date").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();

        builder.HasOne(entity => entity.OrdenImportacion)
            .WithMany(entity => entity.GastosImportacion)
            .HasForeignKey(entity => entity.OrdenImportacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Moneda)
            .WithMany(entity => entity.GastosImportacion)
            .HasForeignKey(entity => entity.MonedaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
