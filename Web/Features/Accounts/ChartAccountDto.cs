namespace BrilliantSystem.Web.Models;

public class ChartAccountDto
{
    public Guid Id { get; set; }
    public int Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public bool IsLeaf { get; set; }
    public int Type { get; set; }
    public decimal TotalDr { get; set; }
    public decimal TotalCr { get; set; }
    public decimal Balance { get; set; }
    public List<ChartAccountDto> Children { get; set; } = new();
}
