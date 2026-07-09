using BetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BetManagementSystem.Data.Configurations
{
    public class BettingAccountConfiguration : IEntityTypeConfiguration<BettingAccount>
    {
        public void Configure(EntityTypeBuilder<BettingAccount> builder)
        {
            builder.ToTable("BettingAccounts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.AccountNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasOne(x => x.User)
                .WithMany(x => x.Accounts)
                .HasForeignKey(x => x.UserId);

            builder.Property(x => x.OutstandingBalance)
                .HasPrecision(18, 2)
                .HasDefaultValue(0m);

            builder.Property(x => x.IsClosed)
                .HasDefaultValue(false);

            builder.HasIndex(x => x.AccountNumber)
                .IsUnique()
                .HasDatabaseName("IX_BettingAccounts_AccountNumber");

            builder.HasIndex(x => x.UserId)
                .HasDatabaseName("IX_BettingAccounts_UserId");

            builder.HasMany(x => x.Transactions)
                .WithOne(x => x.BettingAccount)
                .HasForeignKey(x => x.BettingAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
