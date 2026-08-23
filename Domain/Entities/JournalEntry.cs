using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class JournalEntry : BaseEntity
    {
        // ─── Identity ───────────────────────────────────────────
        public string EntryNumber { get; private set; }     // "JE-2025-00001"
        public DateOnly Date { get; private set; }
        public string Description { get; private set; }
        public string? Reference { get; private set; }      // "PO-123" / "SO-456"

        // ─── Source (إيه العملية اللي ولّدت القيد) ─────────────
        public JournalEntrySource SourceType { get; private set; }
        public Guid? SourceId { get; private set; }

        // ─── Status ─────────────────────────────────────────────
        public JournalEntryStatus Status { get; private set; }
        public DateTime? PostedAt { get; private set; }
        public Guid? PostedByUserId { get; private set; }

        // ─── Navigation ─────────────────────────────────────────
        public IReadOnlyCollection<JournalEntryLine> Lines => _lines.AsReadOnly();
        private readonly List<JournalEntryLine> _lines = new();
        public ApplicationUser? PostedBy { get; private set; }

        public static JournalEntry Create(
            string entryNumber,
            DateOnly date,
            string description,
            JournalEntrySource sourceType,
            Guid? sourceId = null,
            string? reference = null)
        {
            return new JournalEntry
            {
                EntryNumber = entryNumber,
                Date = date,
                Description = description,
                SourceType = sourceType,
                SourceId = sourceId,
                Reference = reference,
                Status = JournalEntryStatus.Draft
            };
        }

        // ─── Behavior ────────────────────────────────────────────

        public void AddLine(Guid accountId, decimal debit, decimal credit, string? description = null)
        {
            if (Status != JournalEntryStatus.Draft)
                throw new InvalidOperationException("Cannot modify a posted or void entry.");

            if (debit < 0 || credit < 0)
                throw new ArgumentException("Amounts cannot be negative.");

            if (debit == 0 && credit == 0)
                throw new ArgumentException("Line must have either a debit or credit amount.");

            if (debit > 0 && credit > 0)
                throw new ArgumentException("A line cannot have both debit and credit.");

            _lines.Add(JournalEntryLine.Create(Id, accountId, debit, credit, description));
        }

        public void Post(Guid postedByUserId)
        {
            if (Status != JournalEntryStatus.Draft)
                throw new InvalidOperationException("Only draft entries can be posted.");

            EnsureBalanced();

            Status = JournalEntryStatus.Posted;
            PostedAt = DateTime.UtcNow;
            PostedByUserId = postedByUserId;
        }

        public JournalEntry Void(string entryNumber, Guid voidedByUserId)
        {
            if (Status != JournalEntryStatus.Posted)
                throw new InvalidOperationException("Only posted entries can be voided.");

            Status = JournalEntryStatus.Void;

            // إنشاء قيد عكسي تلقائياً
            var reversing = Create(
                entryNumber: entryNumber,
                date: DateOnly.FromDateTime(DateTime.UtcNow),
                description: $"Reversal of {EntryNumber}",
                sourceType: JournalEntrySource.Manual,
                reference: EntryNumber
            );

            foreach (var line in _lines)
            {
                reversing.AddLine(
                    accountId: line.AccountId,
                    debit: line.CreditAmount,   // عكس
                    credit: line.DebitAmount,    // عكس
                    description: line.Description
                );
            }

            reversing.Post(voidedByUserId);
            return reversing;
        }

        private void EnsureBalanced()
        {
            var totalDebits = _lines.Sum(l => l.DebitAmount);
            var totalCredits = _lines.Sum(l => l.CreditAmount);

            if (totalDebits != totalCredits)
                throw new InvalidOperationException(
                    $"Journal entry is not balanced. Debits: {totalDebits}, Credits: {totalCredits}");

            if (!_lines.Any())
                throw new InvalidOperationException("Journal entry must have at least one line.");
        }

        // ─── Computed ────────────────────────────────────────────
        public decimal TotalDebits => _lines.Sum(l => l.DebitAmount);
        public decimal TotalCredits => _lines.Sum(l => l.CreditAmount);
        public bool IsBalanced => TotalDebits == TotalCredits;
    }
}
