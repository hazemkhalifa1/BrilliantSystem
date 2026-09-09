
namespace BrilliantSystem.Web.Models;


public class LeafAccountsDto
{
    public Guid Id { get; set; }
    public int Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ParentName { get; set; } = string.Empty;
    public int Level { get; set; }
    public bool IsLeaf { get; set; }
    public int Type { get; set; }
}
