using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class AddOrderConfiguration : IEntityTypeConfiguration<AddOrder>
    {
        public void Configure(EntityTypeBuilder<AddOrder> builder)
        {
            builder.HasMany(p => p.OrderItems)
                .WithOne(oi => oi.AddOrder)
                .HasForeignKey(oi => oi.AddOrderId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(p => p.Supplier)
                .WithMany(s => s.AddOrders)
                .HasForeignKey(a => a.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
