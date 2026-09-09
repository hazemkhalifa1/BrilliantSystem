namespace BrilliantSystem.Application.Features.JournalEntries.Dtos
{
    public class JournalEntryLineDto
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string AccountName { get; set; } = null!;
        public string MainAccountName { get; set; } = null!;
        public string SubAccountName { get; set; } = null!;
        public string PartialAccountName { get; set; } = null!;
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string? Description { get; set; }
    }
}
