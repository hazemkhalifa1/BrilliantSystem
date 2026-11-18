using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class ContractRenewConfiguration : IEntityTypeConfiguration<ContractRenew>
    {
        public void Configure(EntityTypeBuilder<ContractRenew> builder)
        {
            builder.HasOne(cr => cr.Employee)
                   .WithMany(e => e.ContractRenews)
                   .HasForeignKey(cr => cr.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            // One renewal per employee per date, and the employee's history is
            // always read newest-first.
            builder.HasIndex(cr => new { cr.EmployeeId, cr.RenewDate })
                   .IsUnique();

            builder.Property(cr => cr.FilePath)
                   .HasMaxLength(500);
        }
    }
}
