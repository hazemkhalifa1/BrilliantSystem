using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.JournalEntries.Commands.DeleteJournalEntry
{
    public record DeleteJournalEntryCommand(Guid Id) : ICommand<bool>;
}
