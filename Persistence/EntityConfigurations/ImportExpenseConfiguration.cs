using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;

namespace Persistence.EntityConfigurations;

public class ImportExpenseConfiguration : IEntityTypeConfiguration<ImportExpense>
{
    public void Configure(EntityTypeBuilder<ImportExpense> builder)
    {
        builder.ToTable("ImportExpenses");

        builder.HasKey(expense => expense.Id);

        builder.Property(expense => expense.ExpenseType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(expense => expense.DistributionMethod)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(expense => expense.Description)
            .HasMaxLength(500);

        builder.Property(expense => expense.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(expense => expense.ExpenseDate)
            .IsRequired();

        builder.Property(expense => expense.EstaActivo)
            .IsRequired();

        builder.HasOne(expense => expense.ImportOrder)
            .WithMany(order => order.Expenses)
            .HasForeignKey(expense => expense.ImportOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(expense => expense.Currency)
            .WithMany(currency => currency.ImportExpenses)
            .HasForeignKey(expense => expense.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
