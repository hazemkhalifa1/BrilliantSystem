namespace BrilliantSystem.Web.Models;

public class DailyAttendanceDto
{
    public Guid? EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;

    public DateOnly Date { get; set; }

    public DateTime? TimeIn { get; set; }
    public TimeSpan TotalLate { get; set; }
    public DateTime? TimeOut { get; set; }

    public int Status { get; set; }
}