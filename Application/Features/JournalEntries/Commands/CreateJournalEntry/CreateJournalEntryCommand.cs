using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.JournalEntries.Commands.CreateJournalEntry
{
    public record CreateJournalEntryCommand : ICommand<bool>
    {
        public DateOnly Date { get; set; }
        public string Description { get; set; } = null!;
        public string Reference { get; set; } = null!;
        public JournalEntrySource SourceType { get; set; }
        public Guid? SourceId { get; set; }
        public Guid CreatedByUserId { get; set; }
        public List<CreateJournalEntryLineCommand> JournalEntryLines { get; set; } = new List<CreateJournalEntryLineCommand>();
    }

    public class CreateJournalEntryLineCommand
    {
        public Guid AccountId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string? Description { get; set; }
    }
}
