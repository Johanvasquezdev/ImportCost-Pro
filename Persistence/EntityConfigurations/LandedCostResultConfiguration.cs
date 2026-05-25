using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class LandedCostResultConfiguration : IEntityTypeConfiguration<LandedCostResult>
{
    public void Configure(EntityTypeBuilder<LandedCostResult> builder)
    {
        builder.ToTable("LandedCostResults");

        builder.HasKey(result => result.Id);

        builder.Property(result => result.FobLocalAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.AllocatedFreight)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.AllocatedInsurance)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.AllocatedExpenses)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.CifAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.TariffAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.SelectiveTaxAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.CustomsServiceFeeAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.ItbisAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.TotalImportedCost)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.UnitCost)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.SuggestedSalePrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(result => result.CalculatedAt)
            .IsRequired();

        builder.Property(result => result.EstaActivo)
            .IsRequired();

        builder.HasIndex(result => result.OrderDetailId)
            .IsUnique();

        builder.HasOne(result => result.ImportOrder)
            .WithMany(order => order.LandedCostResults)
            .HasForeignKey(result => result.ImportOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(result => result.OrderDetail)
            .WithOne(detail => detail.LandedCostResult)
            .HasForeignKey<LandedCostResult>(result => result.OrderDetailId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
