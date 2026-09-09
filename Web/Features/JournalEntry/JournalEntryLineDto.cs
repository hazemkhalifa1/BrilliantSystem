namespace BrilliantSystem.Web.Models;

public class JournalEntryLineDto
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string? Description { get; set; }
    public string? PartialAccountName { get; set; }
    public string? SubAccountName { get; set; }
    public string? MainAccountName { get; set; }
}