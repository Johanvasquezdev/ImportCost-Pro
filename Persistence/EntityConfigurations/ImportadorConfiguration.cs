using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Configura el mapeo EF Core de Importador, incluyendo tabla, columnas, indices y relaciones.
public class ImportadorConfiguration : IEntityTypeConfiguration<Importador>
{
    // Aplica las reglas de mapeo, restricciones y relaciones de la entidad en EF Core.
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

        builder.HasOne(entity => entity.Pais)
            .WithMany()
            .HasForeignKey(entity => entity.PaisId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
