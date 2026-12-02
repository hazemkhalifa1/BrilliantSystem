namespace BrilliantSystem.Application.Features.Attendance.Dtos
{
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

        /// <summary>Days in the period where the employee has any log (any status).</summary>
        public int DaysLogged { get; set; }

        /// <summary>Logged days with any status other than Absent.</summary>
        public int PresentDays { get; set; }

        /// <summary>Logged days the employee arrived late (LateArrival / LateAndEarlyLeave or TotalLate > 0).</summary>
        public int LateArrivalDays { get; set; }

        /// <summary>Late minutes accumulated in the period.</summary>
        public int LateMinutes { get; set; }

        /// <summary>Logged days with EarlyLeave / LateAndEarlyLeave.</summary>
        public int EarlyLeaveDays { get; set; }

        /// <summary>Days marked Absent by an actual log with Status = Absent.</summary>
        public int AbsentMarkedDays { get; set; }

        /// <summary>Captured working days (days with any logs) the employee has no log for,
        /// counted from their hiring date — "no punch" absences.</summary>
        public int AbsentNoLogDays { get; set; }

        /// <summary>Leave days (LeaveRecords overlapping the period).</summary>
        public decimal LeaveDays { get; set; }
    }

    /// <summary>
    /// Attendance report: per-employee rows plus grand totals.
    /// </summary>
    public class AttendanceReportDto
    {
        public DateOnly From { get; set; }
        public DateOnly To { get; set; }

        /// <summary>Distinct days in the period that carry at least one log.</summary>
        public int CapturedDays { get; set; }

        /// <summary>One entry per captured day, for the daily chart.</summary>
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

        /// <summary>Employees with a log on this day (any non-absent status).</summary>
        public int Present { get; set; }

        /// <summary>Employees absent this day (no log / marked absent, excluding leave).</summary>
        public int Absent { get; set; }

        /// <summary>Employees on approved leave/vacation overlapping this day.</summary>
        public int Vacation { get; set; }

        /// <summary>Employees that arrived late this day.</summary>
        public int Late { get; set; }

        public List<string> PresentNames { get; set; } = new();
        public List<string> AbsentNames { get; set; } = new();
        public List<string> VacationNames { get; set; } = new();
    }
}
