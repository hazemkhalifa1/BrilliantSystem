namespace BrilliantSystem.Web.Models;

public class HiringDocTypeSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public List<HiringDocItem> HiringDocDtos { get; set; } = new();
}
