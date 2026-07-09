using BetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BetManagementSystem.Data.Configurations
{
    public class BetConfiguration : IEntityTypeConfiguration<Bet>
    {
        public void Configure(EntityTypeBuilder<Bet> builder)
        {
            builder.ToTable("Bets");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.PlacedAtUtc)
                .IsRequired();

            builder.Property(x => x.Stake)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.TotalOdds)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.PotentialPayout)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Summary)
                .HasMaxLength(250)
                .IsRequired();

            builder.Property(x => x.SelectionsJson)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.BettingAccount)
                .WithMany()
                .HasForeignKey(x => x.BettingAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.UserId)
                .HasDatabaseName("IX_Bets_UserId");

            builder.HasIndex(x => x.BettingAccountId)
                .HasDatabaseName("IX_Bets_BettingAccountId");

            builder.HasIndex(x => x.PlacedAtUtc)
                .HasDatabaseName("IX_Bets_PlacedAtUtc");
        }
    }
}
