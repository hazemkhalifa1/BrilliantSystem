namespace BrilliantSystem.Domain.Entities
{
    public class JournalEntryLine : BaseEntity
    {
        public Guid JournalEntryId { get; set; }
        public Guid AccountId { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string? Description { get; set; }

        // Navigation
        public JournalEntry JournalEntry { get; set; } = null!;
        public Account Account { get; set; } = null!;

        private JournalEntryLine() { }

        internal static JournalEntryLine Create(
            Guid journalEntryId,
            Guid accountId,
            decimal debit,
            decimal credit,
            string? description)
        {
            return new JournalEntryLine
            {
                JournalEntryId = journalEntryId,
                AccountId = accountId,
                DebitAmount = debit,
                CreditAmount = credit,
                Description = description
            };
        }
    }
}
