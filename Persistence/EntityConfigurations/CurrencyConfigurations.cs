using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.ToTable("Currencies");

        builder.HasKey(currency => currency.Id);

        builder.Property(currency => currency.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(currency => currency.CodigoIso)
            .IsRequired()
            .HasMaxLength(3)
            .IsFixedLength();

        builder.Property(currency => currency.Symbol)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(currency => currency.IsLocalCurrency)
            .IsRequired();

        builder.Property(currency => currency.EstaActivo)
            .IsRequired();

        builder.HasIndex(currency => currency.CodigoIso)
            .IsUnique();
    }
}
