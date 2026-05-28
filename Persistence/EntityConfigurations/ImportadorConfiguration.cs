using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Define la clase ImportadorConfiguration y agrupa su comportamiento principal.
public class ImportadorConfiguration : IEntityTypeConfiguration<Importador>
{
    // Ejecuta la operacion Configure y devuelve el resultado correspondiente.
    public void Configure(EntityTypeBuilder<Importador> builder)
    {
        builder.ToTable("Importadores");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(entity => entity.RNC).IsRequired().HasMaxLength(20);
        builder.Property(entity => entity.Telefono).HasMaxLength(20);
        builder.Property(entity => entity.Email).HasMaxLength(150);
        builder.Property(entity => entity.Direccion).HasMaxLength(200);
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => entity.RNC).IsUnique();
    }
}
