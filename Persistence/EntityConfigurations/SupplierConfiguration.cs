using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers");

        builder.HasKey(supplier => supplier.Id);

        builder.Property(supplier => supplier.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(supplier => supplier.TaxIdentification)
            .HasMaxLength(30);

        builder.Property(supplier => supplier.Address)
            .HasMaxLength(250);

        builder.Property(supplier => supplier.Phone)
            .HasMaxLength(30);

        builder.Property(supplier => supplier.Email)
            .HasMaxLength(150);

        builder.Property(supplier => supplier.EstaActivo)
            .IsRequired();

        builder.HasOne(supplier => supplier.Country)
            .WithMany(country => country.Suppliers)
            .HasForeignKey(supplier => supplier.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(supplier => supplier.MainCurrency)
            .WithMany(currency => currency.Suppliers)
            .HasForeignKey(supplier => supplier.MainCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
