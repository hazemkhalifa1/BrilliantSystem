using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasMany(e => e.LeaveRecords)
                   .WithOne(lr => lr.Employee)
                   .HasForeignKey(lr => lr.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(e => e.Name);

            builder.HasMany(e => e.EmployeeHiringDocs)
                   .WithOne(ehd => ehd.Employee)
                   .HasForeignKey(ehd => ehd.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.DailyAttendanceLogs)
                   .WithOne(dal => dal.Employee)
                   .HasForeignKey(dal => dal.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Department)
                   .WithMany(d => d.Employees)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(e => e.Imprest)
                   .HasPrecision(18, 4);

            builder.HasOne(e => e.Shift)
                   .WithMany(s => s.Employees)
                   .HasForeignKey(e => e.ShiftId);

            builder.HasOne(e => e.ApplicationUser)
                   .WithOne(a => a.Employee)
                   .HasForeignKey<Employee>(e => e.ApplicationUserId);

            builder.Property(e => e.Salary)
                   .HasPrecision(18, 4);

            builder.HasOne(e => e.HiringDocType)
                   .WithMany(hdt => hdt.Employees)
                   .HasForeignKey(e => e.HiringDocTypeId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
