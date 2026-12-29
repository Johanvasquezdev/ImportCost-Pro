using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class DetalleProductoConfiguration : IEntityTypeConfiguration<DetalleProducto>
{
    public void Configure(EntityTypeBuilder<DetalleProducto> builder)
    {
        builder.ToTable("DetallesProducto");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Cantidad).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PrecioUnitarioFOB).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.MargenDeseado).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.FOBSubtotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => new { entity.WorkspaceId, entity.OrdenImportacionId, entity.ProductoId }).IsUnique();

        builder.HasOne(entity => entity.OrdenImportacion)
            .WithMany(entity => entity.DetallesProducto)
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.OrdenImportacionId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Producto)
            .WithMany(entity => entity.DetallesOrden)
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.ProductoId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
