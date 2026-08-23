using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class HiringDocConfiguration : IEntityTypeConfiguration<HiringDoc>
    {
        public void Configure(EntityTypeBuilder<HiringDoc> builder)
        {

            builder.HasOne(h => h.HiringDocType)
                   .WithMany(ht => ht.HiringDocs)
                   .HasForeignKey(h => h.HiringDocTypeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(h => h.EmployeeHiringDoc)
                   .WithOne(ehd => ehd.HiringDoc)
                   .HasForeignKey(ehd => ehd.HiringDocId)
                   .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
