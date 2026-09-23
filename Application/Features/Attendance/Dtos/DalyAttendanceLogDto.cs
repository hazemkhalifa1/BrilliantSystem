namespace BrilliantSystem.Application.Features.Attendance.Dtos
{
    public class DalyAttendanceLogDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public DateTime? TimeIn { get; set; }
        public TimeSpan TotalLate { get; set; }
        public DateTime? TimeOut { get; set; }
        public int Status { get; set; }
    }
}
