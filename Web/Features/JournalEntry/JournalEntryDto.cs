namespace BrilliantSystem.Web.Models;

public class JournalEntryDto
{
    public Guid Id { get; set; }
    public int EntryNumber { get; set; }
    public int DocNum { get; set; }
    public DateOnly Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public int SourceType { get; set; }
    public Guid? SourceId { get; set; }
    public DateTime? PostedAt { get; set; }
    public string? PostedByUserName { get; set; }
    public List<JournalEntryLineDto> Lines { get; set; } = new();
}