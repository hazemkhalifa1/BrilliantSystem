namespace BrilliantSystem.Web.Models;

public class HiringDocTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<HiringDocItem> HiringDocDtos { get; set; } = new();
}
public class HiringDocTypeNameDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
