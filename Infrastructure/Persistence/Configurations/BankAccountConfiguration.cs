using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
    {
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.Property(ba => ba.Balance)
                   .HasPrecision(18, 4);

            builder.HasOne(ba => ba.Bank)
                   .WithMany(b => b.BankAccounts)
                   .HasForeignKey(ba => ba.BankId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}