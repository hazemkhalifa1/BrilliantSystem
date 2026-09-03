namespace BrilliantSystem.Application.Features.JournalEntries.Dtos
{
    public class JournalEntryLineDto
    {
        public string AccountName { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string? Description { get; set; }
    }
}
