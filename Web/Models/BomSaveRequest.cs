namespace BrilliantSystem.Web.Models;

public class BomSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public Guid FinalProductId { get; set; }
    public List<BomItemInput> BOMListItems { get; set; } = new();
}
