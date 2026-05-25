using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class OrderDetailConfiguration : IEntityTypeConfiguration<OrderDetail>
{
    public void Configure(EntityTypeBuilder<OrderDetail> builder)
    {
        builder.ToTable("OrderDetails");

        builder.HasKey(detail => detail.Id);

        builder.Property(detail => detail.Quantity)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(detail => detail.UnitFobPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(detail => detail.TotalFob)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(detail => detail.EstaActivo)
            .IsRequired();

        builder.HasIndex(detail => new { detail.ImportOrderId, detail.ProductId })
            .IsUnique();

        builder.HasOne(detail => detail.ImportOrder)
            .WithMany(order => order.Details)
            .HasForeignKey(detail => detail.ImportOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(detail => detail.Product)
            .WithMany(product => product.OrderDetails)
            .HasForeignKey(detail => detail.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
