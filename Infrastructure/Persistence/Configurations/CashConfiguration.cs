using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class CashConfiguration : IEntityTypeConfiguration<Cash>
    {
        public void Configure(EntityTypeBuilder<Cash> builder)
        {
            builder.Property(c => c.Balance).HasPrecision(18, 4);
            builder.HasMany(c => c.CashTransactions)
                   .WithOne(t => t.Cash)
                   .HasForeignKey(t => t.CashId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(c => c.MonetaryCategories)
                   .WithOne(m => m.Cash)
                   .HasForeignKey(m => m.CashId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(c => c.Advances)
                   .WithOne(a => a.Cash)
                   .HasForeignKey(a => a.CashId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
