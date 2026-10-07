using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class ReleaseOrderConfiguration : IEntityTypeConfiguration<ReleaseOrder>
    {
        public void Configure(EntityTypeBuilder<ReleaseOrder> builder)
        {
            builder.HasOne(p => p.Customer)
                .WithMany()
                .HasForeignKey(p => p.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.SheetOffer)
                .WithOne()
                .HasForeignKey<ReleaseOrder>(so => so.SheetOfferId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Request)
                .WithOne()
                .HasForeignKey<ReleaseOrder>(ro => ro.RequestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.OrderItems)
                .WithOne(oi => oi.ReleaseOrder)
                .HasForeignKey(oi => oi.ReleaseOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
