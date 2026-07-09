using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BetManagementSystem.Models;

namespace BetManagementSystem.Data.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TransactionDate)
                .IsRequired();

            builder.Property(x => x.CaptureDate)
                .IsRequired();

            builder.Property(x => x.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.HasIndex(x => x.BettingAccountId)
                .HasDatabaseName("IX_Transactions_BettingAccountId");

            builder.HasIndex(x => x.TransactionDate)
                .HasDatabaseName("IX_Transactions_TransactionDate");
        }
    }
}
