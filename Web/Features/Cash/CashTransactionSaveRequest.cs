namespace BrilliantSystem.Web.Models;

public class CashTransactionSaveRequest
{
    public Guid CashId { get; set; }
    public Guid AccountId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public int? DocNum { get; set; }
    public int TransactionType { get; set; }
}