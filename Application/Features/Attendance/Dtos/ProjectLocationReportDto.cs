namespace BrilliantSystem.Application.Features.Attendance.Dtos
{
    public class ProjectLocationHoursDto
    {
        public string Location { get; set; } = string.Empty;
        public double Hours { get; set; }
        public int Days { get; set; }
    }

    public class ProjectLocationSummaryDto
    {
        public string Location { get; set; } = string.Empty;
        public double TotalHours { get; set; }
        public int EmployeeCount { get; set; }
        public int DaysCount { get; set; }
    }

    public class ProjectLocationEmployeeRowDto
    {
        public Guid EmployeeId { get; set; }
        public int EmployeeCode { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public double TotalHours { get; set; }
        public int DaysLogged { get; set; }
        public List<ProjectLocationHoursDto> Locations { get; set; } = new();
    }

    public class ProjectLocationReportDto
    {
        public DateOnly From { get; set; }
        public DateOnly To { get; set; }
        public int CapturedDays { get; set; }
        public int TotalEmployees { get; set; }
        public int TotalLocations { get; set; }
        public double TotalHours { get; set; }
        public List<ProjectLocationSummaryDto> Locations { get; set; } = new();
        public List<ProjectLocationEmployeeRowDto> Rows { get; set; } = new();
    }
}
