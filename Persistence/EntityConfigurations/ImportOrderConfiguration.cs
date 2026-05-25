using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class ImportOrderConfiguration : IEntityTypeConfiguration<ImportOrder>
{
    public void Configure(EntityTypeBuilder<ImportOrder> builder)
    {
        builder.ToTable("ImportOrders");

        builder.HasKey(order => order.Id);

        builder.Property(order => order.OrderNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(order => order.OrderDate)
            .IsRequired();

        builder.Property(order => order.Status)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(order => order.InternationalFreight)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(order => order.InternationalInsurance)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(order => order.ProfitMarginPercentage)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(order => order.EstaActivo)
            .IsRequired();

        builder.HasIndex(order => order.OrderNumber)
            .IsUnique();

        builder.HasOne(order => order.Importer)
            .WithMany(importer => importer.ImportOrders)
            .HasForeignKey(order => order.ImporterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(order => order.Supplier)
            .WithMany(supplier => supplier.ImportOrders)
            .HasForeignKey(order => order.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(order => order.OriginCountry)
            .WithMany(country => country.ImportOrders)
            .HasForeignKey(order => order.OriginCountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(order => order.Currency)
            .WithMany(currency => currency.ImportOrders)
            .HasForeignKey(order => order.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
