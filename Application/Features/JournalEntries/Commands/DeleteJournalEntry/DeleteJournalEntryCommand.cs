using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.JournalEntries.Commands.DeleteJournalEntry
{
    public record DeleteJournalEntryCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
    }
}