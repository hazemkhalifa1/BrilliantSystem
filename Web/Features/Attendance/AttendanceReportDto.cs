namespace BrilliantSystem.Web.Models;

/// <summary>
/// One employee row of the attendance report for a period.
/// </summary>
public class AttendanceReportRowDto
{
    public Guid EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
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

/// <summary>Per-day people counts used by the daily chart.</summary>
public class AttendanceReportDayDto
{
    public DateOnly Date { get; set; }
    public int Present { get; set; }
    public int Absent { get; set; }
    public int Vacation { get; set; }
    public int Late { get; set; }

    public List<string> PresentNames { get; set; } = new();
    public List<string> AbsentNames { get; set; } = new();
    public List<string> VacationNames { get; set; } = new();
}
