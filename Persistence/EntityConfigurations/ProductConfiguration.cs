using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(product => product.Id);

        builder.Property(product => product.ReferenceCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(product => product.Description)
            .HasMaxLength(500);

        builder.Property(product => product.UnitOfMeasure)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(product => product.WeightKg)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(product => product.LengthCm)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(product => product.WidthCm)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(product => product.HeightCm)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(product => product.EstaActivo)
            .IsRequired();

        builder.HasIndex(product => product.ReferenceCode)
            .IsUnique();

        builder.HasOne(product => product.TariffCategory)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.TariffCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
