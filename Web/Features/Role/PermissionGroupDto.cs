namespace BrilliantSystem.Web.Models;

public class PermissionGroupDto
{
    public string Key { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public List<string> Permissions { get; set; } = [];
}