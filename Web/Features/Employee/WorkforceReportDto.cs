namespace BrilliantSystem.Web.Models;

public class WorkforceReportDto
{
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }

    public int Total { get; set; }
    public int Active { get; set; }
    public int Inactive { get; set; }
    public int Terminated { get; set; }
    public int NewHires { get; set; }
    public int Left { get; set; }

    public List<WorkforceReportPeriodDto> Periods { get; set; } = new();
    public List<WorkforceReportDepartmentDto> Departments { get; set; } = new();
    public List<WorkforceReportEmployeeDto> NewHireRows { get; set; } = new();
    public List<WorkforceReportEmployeeDto> LeftRows { get; set; } = new();
}
