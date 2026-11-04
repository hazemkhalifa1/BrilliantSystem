namespace BrilliantSystem.Web.Models;

public class BomListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid FinalProductId { get; set; }
    public string FinalProductName { get; set; } = string.Empty;
    public List<BomListItemDto> BOMListItemDtos { get; set; } = new();
}

public class BomListNames
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
