namespace BrilliantSystem.Web.Models;

public class CashSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public List<MonetaryCategoryDto> MonetaryCategories { get; set; } = new();
}