using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class CashTransactionConfiguration : IEntityTypeConfiguration<CashTransaction>
    {
        public void Configure(EntityTypeBuilder<CashTransaction> builder)
        {
            builder.Property(c => c.Amount).HasPrecision(18, 4);
            builder.HasOne(c => c.Account)
                   .WithMany()
                   .HasForeignKey(c => c.AccountId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(c => c.AppUser)
                   .WithMany()
                   .HasForeignKey(c => c.AppUserId)
                   .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
