namespace BrilliantSystem.Web.Models;

public class DepartmentDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? ManagerId { get; set; }
    public string ManagerName { get; set; } = string.Empty;
}

public class DepartmentNameDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}
