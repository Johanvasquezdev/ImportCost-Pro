using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class TaxConfigurationConfiguration : IEntityTypeConfiguration<TaxConfiguration>
{
    public void Configure(EntityTypeBuilder<TaxConfiguration> builder)
    {
        builder.ToTable("TaxConfigurations");

        builder.HasKey(configuration => configuration.Id);

        builder.Property(configuration => configuration.GeneralItbisPercentage)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(configuration => configuration.CustomsServiceFeePercentage)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(configuration => configuration.EffectiveDate)
            .IsRequired();

        builder.Property(configuration => configuration.EstaActivo)
            .IsRequired();
    }
}
