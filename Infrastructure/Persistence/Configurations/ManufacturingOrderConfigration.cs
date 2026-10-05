using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class ManufacturingOrderConfigration : IEntityTypeConfiguration<ManufacturingOrder>
    {
        public void Configure(EntityTypeBuilder<ManufacturingOrder> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.BOMList)
                   .WithMany()
                   .HasForeignKey(x => x.BOMListId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Request)
                   .WithOne()
                   .HasForeignKey<ManufacturingOrder>(x => x.RequestId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(x => x.Notes).HasMaxLength(1000);
        }
    }
}