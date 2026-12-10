using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class DailyAttendanceLog : BaseEntity
    {
        public int EmployeeCode { get; set; }
        public DateOnly Date { get; set; }
        public DateTime? TimeIn { get; set; }
        public DateTime? TimeOut { get; set; }
        public TimeSpan TotalLate { get; set; }
        public TimeSpan TotalOvertime { get; set; }
        public string? Notes { get; set; }
        public Guid? EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public AttendanceDailyStatus Status { get; set; }

    }
}
