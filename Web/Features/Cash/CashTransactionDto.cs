namespace BrilliantSystem.Web.Models;

public class CashTransactionDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public int DocNum { get; set; }
    public int TransactionType { get; set; }
    public Guid CashId { get; set; }
    public Guid AccountId { get; set; }
    public string CashName { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
}