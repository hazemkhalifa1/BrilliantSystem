using System.Text.Json.Serialization;

namespace BrilliantSystem.Web.Models;

public class JournalEntrySaveRequest
{
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public string Description { get; set; } = string.Empty;
    public int? DocNum { get; set; }
    public int SourceType { get; set; }
    [JsonPropertyName("journalEntryLines")]
    public List<JournalEntryLineSaveRequest> Lines { get; set; } = new();
}