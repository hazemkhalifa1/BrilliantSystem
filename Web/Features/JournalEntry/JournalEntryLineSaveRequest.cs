namespace BrilliantSystem.Web.Models;

public class JournalEntryLineSaveRequest
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string? Description { get; set; }
}