using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

// Define la clase CategoriaArancelariaConfiguration y agrupa su comportamiento principal.
public class CategoriaArancelariaConfiguration : IEntityTypeConfiguration<CategoriaArancelaria>
{
    // Ejecuta la operacion Configure y devuelve el resultado correspondiente.
    public void Configure(EntityTypeBuilder<CategoriaArancelaria> builder)
    {
        builder.ToTable("CategoriasArancelarias");
        builder.HasKey(entity => entity.Id);
        builder.Ignore(entity => entity.Activa);
        builder.Property(entity => entity.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(entity => entity.Codigo).IsRequired().HasMaxLength(30);
        builder.Property(entity => entity.PorcentajeArancel).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PorcentajeITBIS).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.PorcentajeImpuestoSelectivo).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => entity.Codigo).IsUnique();
    }
}
