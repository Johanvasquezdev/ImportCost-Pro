using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Define la clase ProveedorConfiguration y agrupa su comportamiento principal.
public class ProveedorConfiguration : IEntityTypeConfiguration<Proveedor>
{
    // Ejecuta la operacion Configure y devuelve el resultado correspondiente.
    public void Configure(EntityTypeBuilder<Proveedor> builder)
    {
        builder.ToTable("Proveedores");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(entity => entity.Contacto).HasMaxLength(100);
        builder.Property(entity => entity.Email).HasMaxLength(150);
        builder.Property(entity => entity.Telefono).HasMaxLength(20);
        builder.Property(entity => entity.Activo).IsRequired();

        builder.HasOne(entity => entity.Pais)
            .WithMany(entity => entity.Proveedores)
            .HasForeignKey(entity => entity.PaisId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Moneda)
            .WithMany(entity => entity.Proveedores)
            .HasForeignKey(entity => entity.MonedaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
