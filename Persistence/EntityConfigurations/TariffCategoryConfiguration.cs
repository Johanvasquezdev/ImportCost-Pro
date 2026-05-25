using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class TariffCategoryConfiguration : IEntityTypeConfiguration<TariffCategory>
{
    public void Configure(EntityTypeBuilder<TariffCategory> builder)
    {
        builder.ToTable("TariffCategories");

        builder.HasKey(category => category.Id);

        builder.Property(category => category.Code)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(category => category.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(category => category.TariffPercentage)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(category => category.ItbisPercentage)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(category => category.SelectiveTaxPercentage)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(category => category.EstaActivo)
            .IsRequired();

        builder.HasIndex(category => category.Code)
            .IsUnique();
    }
}
