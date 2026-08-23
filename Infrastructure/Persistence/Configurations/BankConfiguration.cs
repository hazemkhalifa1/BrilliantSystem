using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class BankConfiguration : IEntityTypeConfiguration<Bank>
    {
        public void Configure(EntityTypeBuilder<Bank> builder)
        {
            builder.HasMany(b => b.BankAccounts)
                   .WithOne(ba => ba.Bank)
                   .HasForeignKey(ba => ba.BankId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}