namespace BrilliantSystem.Web.Models;

public class RoleSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public List<string> PermissionNames { get; set; } = [];
}