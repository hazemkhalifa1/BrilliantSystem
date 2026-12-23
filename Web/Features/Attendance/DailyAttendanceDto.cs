namespace BrilliantSystem.Web.Models;

public class DailyAttendanceDto
{
    public Guid Id { get; set; }
    public Guid? EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int EmployeeCode { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly? TimeIn { get; set; }
    public TimeSpan TotalLate { get; set; }
    public TimeSpan TotalOverTime { get; set; }
    public TimeOnly? TimeOut { get; set; }

    public int Status { get; set; }
    public string? Notes { get; set; }
}