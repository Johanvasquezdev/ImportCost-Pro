using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class GastoImportacionConfiguration : IEntityTypeConfiguration<GastoImportacion>
{
    public void Configure(EntityTypeBuilder<GastoImportacion> builder)
    {
        builder.ToTable("GastosImportacion");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Monto).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Fecha).HasColumnType("date").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();

        builder.HasOne(entity => entity.OrdenImportacion)
            .WithMany(entity => entity.GastosImportacion)
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.OrdenImportacionId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Moneda)
            .WithMany(entity => entity.GastosImportacion)
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.MonedaId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
