using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class AdvanceConfiguration : IEntityTypeConfiguration<Advance>
    {
        public void Configure(EntityTypeBuilder<Advance> builder)
        {
            builder.Property(a => a.Amount).HasPrecision(18, 4);
            builder.OwnsMany(a => a.AdvanceMonetaryCategories)
                   .WithOwner(a => a.Advance)
                   .HasForeignKey(a => a.AdvanceId);

        }
    }
}
