using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class BOMListConfigration : IEntityTypeConfiguration<BOMList>
    {
        public void Configure(EntityTypeBuilder<BOMList> builder)
        {

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.FinalProduct)
                   .WithMany()
                   .HasForeignKey(x => x.FinalProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.OwnsMany(x => x.BOMListItems, item =>
            {
                item.WithOwner(x => x.BOMList)
                    .HasForeignKey(x => x.BOMListId);

                item.Property(e => e.Quantity)
                    .HasPrecision(18, 4);

                item.HasOne(x => x.ComponentProduct)
                    .WithMany()
                    .HasForeignKey(x => x.ComponentProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.HasOne(b => b.FinalProduct)
                   .WithOne()
                   .HasForeignKey<BOMList>(b => b.FinalProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.ManufacturingOrder)
                   .WithOne(m => m.BOMList)
                   .HasForeignKey<BOMList>(b => b.ManufacturingOrderId)
                   .OnDelete(DeleteBehavior.Restrict);

        }

    }
}
