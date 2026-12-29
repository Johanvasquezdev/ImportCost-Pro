using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class ImportadorConfiguration : IEntityTypeConfiguration<Importador>
{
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
        builder.HasIndex(entity => new { entity.WorkspaceId, entity.RNC }).IsUnique();

        builder.HasOne(entity => entity.Pais)
            .WithMany()
            .HasForeignKey(entity => new { entity.WorkspaceId, entity.PaisId })
            .HasPrincipalKey(entity => new { entity.WorkspaceId, entity.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
