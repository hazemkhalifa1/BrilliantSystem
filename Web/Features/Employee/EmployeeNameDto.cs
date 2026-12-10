namespace BrilliantSystem.Web.Models;

public class EmployeeNameDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
}
