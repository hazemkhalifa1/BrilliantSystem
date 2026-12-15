namespace BrilliantSystem.Web.Models;

/// <summary>
/// One employee row of the attendance report for a period.
/// </summary>
public class AttendanceReportRowDto
{
    public Guid EmployeeId { get; set; }
    public int EmployeeCode { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public int EmployeeStatus { get; set; }
    public DateTime HiringDate { get; set; }

    public int DaysLogged { get; set; }
    public int PresentDays { get; set; }
    public int LateArrivalDays { get; set; }
    public int LateMinutes { get; set; }
    public int EarlyLeaveDays { get; set; }
    public int AbsentMarkedDays { get; set; }
    public int AbsentNoLogDays { get; set; }
    public decimal LeaveDays { get; set; }
}
