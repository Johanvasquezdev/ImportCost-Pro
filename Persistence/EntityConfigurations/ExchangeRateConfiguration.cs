using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class ExchangeRateConfiguration : IEntityTypeConfiguration<ExchangeRate>
{
    public void Configure(EntityTypeBuilder<ExchangeRate> builder)
    {
        builder.ToTable("ExchangeRates");

        builder.HasKey(exchangeRate => exchangeRate.Id);

        builder.Property(exchangeRate => exchangeRate.Rate)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(exchangeRate => exchangeRate.EffectiveDate)
            .IsRequired();

        builder.Property(exchangeRate => exchangeRate.EstaActivo)
            .IsRequired();

        builder.HasIndex(exchangeRate => new
            {
                exchangeRate.OriginCurrencyId,
                exchangeRate.DestinationCurrencyId,
                exchangeRate.EffectiveDate
            })
            .IsUnique();

        builder.HasOne(exchangeRate => exchangeRate.OriginCurrency)
            .WithMany(currency => currency.OriginExchangeRates)
            .HasForeignKey(exchangeRate => exchangeRate.OriginCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(exchangeRate => exchangeRate.DestinationCurrency)
            .WithMany(currency => currency.DestinationExchangeRates)
            .HasForeignKey(exchangeRate => exchangeRate.DestinationCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
