namespace BrilliantSystem.Web.Models;

public class WorkforceReportEmployeeDto
{
    public Guid Id { get; set; }
    public int EmployeeCode { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public int ContractType { get; set; }
    public DateTime HiringDate { get; set; }
    public int Status { get; set; }
    public DateTime LastUpdated { get; set; }
}
