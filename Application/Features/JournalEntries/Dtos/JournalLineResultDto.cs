namespace BrilliantSystem.Application.Features.JournalEntries.Dtos
{
    public class JournalLineResultDto
    {
        public Guid JournalEntryId { get; set; }
        public int EntryNumber { get; set; }
        public int DocNum { get; set; }
        public DateOnly Date { get; set; }
        public string? Description { get; set; }
        public string? SourceType { get; set; }
        public string? PostedByUserName { get; set; }

        // Line details
        public Guid AccountId { get; set; }
        public string AccountName { get; set; } = null!;
        public string PartialAccountName { get; set; } = null!;
        public string SubAccountName { get; set; } = null!;
        public string MainAccountName { get; set; } = null!;
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string? LineDescription { get; set; }
    }
}
