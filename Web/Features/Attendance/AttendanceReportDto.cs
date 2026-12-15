namespace BrilliantSystem.Web.Models;

/// <summary>
/// Attendance report: per-employee rows plus grand totals.
/// </summary>
public class AttendanceReportDto
{
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }
    public int CapturedDays { get; set; }
    public List<AttendanceReportDayDto> Days { get; set; } = new();
    public List<AttendanceReportRowDto> Rows { get; set; } = new();

    public int TotalPresent { get; set; }
    public int TotalLateArrivalDays { get; set; }
    public int TotalEarlyLeaveDays { get; set; }
    public int TotalAbsentNoLogDays { get; set; }
    public int TotalAbsentMarkedDays { get; set; }
    public decimal TotalLeaveDays { get; set; }
}
