using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Attendance.Dtos
{
    public class DalyAttendanceLogDto
    {
        public Guid Id { get; set; }
        public Guid? EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public DateTime? TimeIn { get; set; }
        public TimeSpan TotalLate { get; set; }
        public DateTime? TimeOut { get; set; }
        public AttendanceDailyStatus Status { get; set; }
        public string? Notes { get; set; }
    }
}
