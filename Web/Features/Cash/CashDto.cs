namespace BrilliantSystem.Web.Models;

public class CashDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public Guid AccountId { get; set; }
    public List<MonetaryCategoryDto> MonetaryCategories { get; set; } = new();
    public List<CashTransactionDto> CashTransactions { get; set; } = new();
    public List<CashAdvanceDto> Advances { get; set; } = new();
}