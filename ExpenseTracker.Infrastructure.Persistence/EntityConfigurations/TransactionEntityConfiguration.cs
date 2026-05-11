using ExpenseTracker.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTracker.Infrastructure.Persistence.EntityConfigurations
{
    public class TransactionEntityConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name).IsRequired().HasMaxLength(60);
            builder.Property(t => t.Type).IsRequired();
            builder.Property(t => t.Date).IsRequired();
            builder.Property(t => t.Amount).HasPrecision(10,2).IsRequired();
            builder.Property(t => t.UserId).IsRequired();
            builder.Property(t => t.CategoryId).IsRequired();
        }
    }
}
