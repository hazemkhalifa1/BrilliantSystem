namespace BrilliantSystem.Web.Models;

public class RoleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsSystem { get; set; }
    public int UserCount { get; set; }
}
public class RoleNamesDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}