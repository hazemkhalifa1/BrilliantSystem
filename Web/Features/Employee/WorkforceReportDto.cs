namespace BrilliantSystem.Web.Models;

public class WorkforceReportEmployeeDto
{
    public Guid Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public int ContractType { get; set; }
    public DateTime HiringDate { get; set; }
    public int Status { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class WorkforceReportDepartmentDto
{
    public string DepartmentName { get; set; } = string.Empty;
    public int Total { get; set; }
    public int Active { get; set; }
    public int Inactive { get; set; }
    public int Terminated { get; set; }
    public int NewHires { get; set; }
    public int Left { get; set; }
}

public class WorkforceReportPeriodDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int Total { get; set; }
    public int Active { get; set; }
    public int NewHires { get; set; }
    public int Left { get; set; }
    public bool IsYear => Month == 0;
}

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
