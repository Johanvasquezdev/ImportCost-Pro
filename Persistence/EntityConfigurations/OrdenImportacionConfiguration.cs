using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class OrdenImportacionConfiguration : IEntityTypeConfiguration<OrdenImportacion>
{
    public void Configure(EntityTypeBuilder<OrdenImportacion> builder)
    {
        builder.ToTable("OrdenesImportacion");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.NumeroOrden).IsRequired().HasMaxLength(50);
        builder.Property(entity => entity.ModalidadTransporte).HasMaxLength(50);
        builder.Property(entity => entity.FOBTotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(entity => entity.Observaciones).HasMaxLength(500);
        builder.Property(entity => entity.FechaCreacion).HasDefaultValueSql("now() at time zone 'utc'");
        builder.Property(entity => entity.Activo).IsRequired();
        builder.HasIndex(entity => entity.NumeroOrden).IsUnique();

        builder.HasOne(entity => entity.Importador)
            .WithMany(entity => entity.OrdenesImportacion)
            .HasForeignKey(entity => entity.ImportadorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Proveedor)
            .WithMany(entity => entity.OrdenesImportacion)
            .HasForeignKey(entity => entity.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.PaisOrigen)
            .WithMany(entity => entity.OrdenesImportacion)
            .HasForeignKey(entity => entity.PaisOrigenId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Moneda)
            .WithMany(entity => entity.OrdenesImportacion)
            .HasForeignKey(entity => entity.MonedaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
