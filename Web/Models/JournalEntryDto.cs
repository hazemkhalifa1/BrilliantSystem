namespace BrilliantSystem.Web.Models;

public class JournalEntryDto
{
    public int EntryNumber { get; set; }
    public DateOnly Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public int SourceType { get; set; }
    public Guid? SourceId { get; set; }
    public DateTime? PostedAt { get; set; }
    public string? PostedByUserName { get; set; }
    public List<JournalEntryLineDto> Lines { get; set; } = new();
}

public class JournalEntryLineDto
{
    public string AccountName { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string? Description { get; set; }
}

public class JournalEntrySaveRequest
{
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public string Description { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public int SourceType { get; set; }
    public List<JournalEntryLineSaveRequest> Lines { get; set; } = new();
}

public class JournalEntryLineSaveRequest
{
    public Guid AccountId { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string? Description { get; set; }
}
