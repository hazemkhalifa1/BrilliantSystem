using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class JournalEntry : BaseEntity
    {
        public int EntryNumber { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; } = null!;
        public string Reference { get; set; } = null!;
        public JournalEntrySource SourceType { get; set; }
        public Guid? SourceId { get; set; }
        public Guid CreatedByUserId { get; set; }
        public IReadOnlyCollection<JournalEntryLine> Lines => _lines.AsReadOnly();
        readonly List<JournalEntryLine> _lines = new();
        public ApplicationUser CreatedByUser { get; set; } = null!;

        public static JournalEntry Create(
            DateOnly date,
            string description,
            JournalEntrySource sourceType,
            Guid userId,
            string reference,
            Guid? sourceId = null
            )
        {
            return new JournalEntry
            {
                Date = date,
                Description = description,
                SourceType = sourceType,
                CreatedByUserId = userId,
                SourceId = sourceId,
                Reference = reference
            };
        }

        public void AddLine(Guid accountId, decimal debit, decimal credit, string? description = null)
        {
            if (debit < 0 || credit < 0)
                throw new ArgumentException("Amounts cannot be negative.");

            if (debit == 0 && credit == 0)
                throw new ArgumentException("Line must have either a debit or credit amount.");

            if (debit > 0 && credit > 0)
                throw new ArgumentException("A line cannot have both debit and credit.");

            _lines.Add(JournalEntryLine.Create(Id, accountId, debit, credit, description));
        }

        public decimal TotalDebits => _lines.Sum(l => l.DebitAmount);
        public decimal TotalCredits => _lines.Sum(l => l.CreditAmount);
        public bool IsBalanced => TotalDebits == TotalCredits;
    }
}
