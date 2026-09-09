using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class DailyAttendanceLogConfiguration : IEntityTypeConfiguration<DailyAttendanceLog>
    {
        public void Configure(EntityTypeBuilder<DailyAttendanceLog> builder)
        {
            builder.ToTable("DailyAttendanceLogs");

            builder.HasIndex(x => new { x.EmployeeCode, x.Date })
                   .IsUnique();

            builder.HasIndex(x => x.Date);

            builder.Property(x => x.EmployeeCode)
                   .HasMaxLength(50)
                   .IsRequired();
        }
    }
}
