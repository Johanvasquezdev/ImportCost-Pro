using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("Countries");

        builder.HasKey(country => country.Id);

        builder.Property(country => country.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(country => country.CodigoIso)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(country => country.EstaActivo)
            .IsRequired();

        builder.HasIndex(country => country.CodigoIso)
            .IsUnique();
    }
}
