namespace BrilliantSystem.Domain.Entities
{
    public class JournalEntryLine : BaseEntity
    {
        public Guid JournalEntryId { get; private set; }
        public Guid AccountId { get; private set; }
        public decimal DebitAmount { get; private set; }
        public decimal CreditAmount { get; private set; }
        public string? Description { get; private set; }

        // Navigation
        public JournalEntry JournalEntry { get; private set; } = null!;
        public Account Account { get; private set; } = null!;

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
