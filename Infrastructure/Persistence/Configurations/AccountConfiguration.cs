using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasOne(a => a.ParentAccount)
                   .WithMany(a => a.SubAccounts)
                   .HasForeignKey(a => a.ParentAccountId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => a.Code);
        }
    }
}