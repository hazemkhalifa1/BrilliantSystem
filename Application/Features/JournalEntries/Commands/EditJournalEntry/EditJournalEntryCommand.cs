using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.JournalEntries.Commands.EditJournalEntry
{
    public record EditJournalEntryCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; } = null!;
        public string Reference { get; set; } = null!;
        public JournalEntrySource SourceType { get; set; }
        public Guid? SourceId { get; set; }
        public Guid CreatedByUserId { get; set; }
        public List<EditJournalEntryLineCommand> JournalEntryLines { get; set; } = new List<EditJournalEntryLineCommand>();
    }

    public class EditJournalEntryLineCommand
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string? Description { get; set; }
    }
}
