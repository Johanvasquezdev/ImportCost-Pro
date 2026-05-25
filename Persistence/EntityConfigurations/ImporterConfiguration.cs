using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class ImporterConfiguration : IEntityTypeConfiguration<Importer>
{
    public void Configure(EntityTypeBuilder<Importer> builder)
    {
        builder.ToTable("Importers");

        builder.HasKey(importer => importer.Id);

        builder.Property(importer => importer.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(importer => importer.TaxIdentification)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(importer => importer.Address)
            .HasMaxLength(250);

        builder.Property(importer => importer.Phone)
            .HasMaxLength(30);

        builder.Property(importer => importer.Email)
            .HasMaxLength(150);

        builder.Property(importer => importer.EstaActivo)
            .IsRequired();

        builder.HasIndex(importer => importer.TaxIdentification)
            .IsUnique();

        builder.HasOne(importer => importer.Country)
            .WithMany(country => country.Importers)
            .HasForeignKey(importer => importer.CountryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
