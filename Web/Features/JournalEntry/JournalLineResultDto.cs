namespace BrilliantSystem.Web.Models;

public class JournalLineResultDto
{
    public Guid JournalEntryId { get; set; }
    public int EntryNumber { get; set; }
    public int DocNum { get; set; }
    public DateOnly Date { get; set; }
    public string? Description { get; set; }
    public string? SourceType { get; set; }
    public string? PostedByUserName { get; set; }

    public Guid AccountId { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public string PartialAccountName { get; set; } = string.Empty;
    public string SubAccountName { get; set; } = string.Empty;
    public string MainAccountName { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string? LineDescription { get; set; }
}
