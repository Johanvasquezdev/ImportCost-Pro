using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Define la clase DetalleProductoConfiguration y agrupa su comportamiento principal.
public class DetalleProductoConfiguration : IEntityTypeConfiguration<DetalleProducto>
{
    // Ejecuta la operacion Configure y devuelve el resultado correspondiente.
    public void Configure(EntityTypeBuilder<DetalleProducto> builder)
    {
        builder.ToTable("DetallesProducto");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Cantidad).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PrecioUnitarioFOB).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.MargenDeseado).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.FOBSubtotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => new { entity.OrdenImportacionId, entity.ProductoId }).IsUnique();

        builder.HasOne(entity => entity.OrdenImportacion)
            .WithMany(entity => entity.DetallesProducto)
            .HasForeignKey(entity => entity.OrdenImportacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Producto)
            .WithMany(entity => entity.DetallesOrden)
            .HasForeignKey(entity => entity.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
