using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class AddOrderConfiguration : IEntityTypeConfiguration<AddOrder>
    {
        public void Configure(EntityTypeBuilder<AddOrder> builder)
        {
            builder.HasOne(p => p.Warehouse)
                .WithMany()
                .HasForeignKey(p => p.WarehouseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.OrderItems)
                .WithOne(oi => oi.AddOrder)
                .HasForeignKey(oi => oi.AddOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
