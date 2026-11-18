using BrilliantSystem.Domain.Entities;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        // List<string> file paths (Custodies / Permissions / Warning) are stored as JSON strings.
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        private static string SerializePaths(List<string>? v) => JsonSerializer.Serialize(v ?? new List<string>(), JsonOpts);

        private static List<string> DeserializePaths(string v)
            => string.IsNullOrWhiteSpace(v)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(v, JsonOpts) ?? new List<string>();

        // Deep comparer — without it EF detects changes by reference only, so
        // mutating the list in place (Add / RemoveAt) is never saved.
        private static ValueComparer<List<string>> CreateComparer() => new(
            (a, b) => SerializePaths(a) == SerializePaths(b),
            v => SerializePaths(v).GetHashCode(),
            v => DeserializePaths(SerializePaths(v)));

        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(e => e.EmployeeCustodies)
                   .HasColumnType("nvarchar(max)")
                   .HasConversion(
                       v => SerializePaths(v),
                       v => DeserializePaths(v))
                   .Metadata.SetValueComparer(CreateComparer());

            builder.Property(e => e.EmployeePermissions)
                   .HasColumnType("nvarchar(max)")
                   .HasConversion(
                       v => SerializePaths(v),
                       v => DeserializePaths(v))
                   .Metadata.SetValueComparer(CreateComparer());

            builder.Property(e => e.EmployeeWarning)
                   .HasColumnType("nvarchar(max)")
                   .HasConversion(
                       v => SerializePaths(v),
                       v => DeserializePaths(v))
                   .Metadata.SetValueComparer(CreateComparer());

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
