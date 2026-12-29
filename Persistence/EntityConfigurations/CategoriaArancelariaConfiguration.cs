using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class CategoriaArancelariaConfiguration : IEntityTypeConfiguration<CategoriaArancelaria>
{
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
        builder.HasIndex(entity => new { entity.WorkspaceId, entity.Codigo }).IsUnique();
    }
}
