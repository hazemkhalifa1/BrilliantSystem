using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class EmployeeHiringDocConfiguration : IEntityTypeConfiguration<EmployeeHiringDoc>
    {
        public void Configure(EntityTypeBuilder<EmployeeHiringDoc> builder)
        {
            // A "not needed" doc record keeps FilePath empty; maxLength only
            // precedent for the free-form note the HR team can leave per doc.
            builder.Property(e => e.Notes)
                   .HasMaxLength(500);
        }
    }
}
