namespace BrilliantSystem.Web.Models;

public class HiringDocSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public Guid HiringDocTypeId { get; set; }
}
