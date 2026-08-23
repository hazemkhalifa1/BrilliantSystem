using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasMany(c => c.Transactions)
                   .WithOne(t => t.Customer)
                   .HasForeignKey(t => t.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(c => c.SheetOffers)
                   .WithOne(s => s.Customer)
                   .HasForeignKey(s => s.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
