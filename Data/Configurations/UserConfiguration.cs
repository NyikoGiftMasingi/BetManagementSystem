using BetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BetManagementSystem.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<Models.ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<Models.ApplicationUser> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.IdNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Surname)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(x => x.IdNumber)
                .IsUnique()
                .HasDatabaseName("IX_Users_IdNumber");

            builder.HasIndex(x => x.Surname)
                .HasDatabaseName("IX_Users_Surname");

            builder.HasMany(x => x.Accounts)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
