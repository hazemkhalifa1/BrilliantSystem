using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
    {
        public void Configure(EntityTypeBuilder<Warehouse> builder)
        {
            builder.HasMany(w => w.ProductWarehouses)
                   .WithOne(pw => pw.Warehouse)
                   .HasForeignKey(pw => pw.WarehouseId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(w => w.Transactions)
                   .WithOne(t => t.Warehouse)
                   .HasForeignKey(t => t.WarehouseId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
