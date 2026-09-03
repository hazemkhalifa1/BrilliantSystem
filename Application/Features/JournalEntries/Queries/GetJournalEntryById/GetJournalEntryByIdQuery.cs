using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.JournalEntries.Dtos;

namespace BrilliantSystem.Application.Features.JournalEntries.Queries.GetJournalEntryById
{
    public record GetJournalEntryByIdQuery(Guid Id) : IQuery<JournalEntryDto>;

}
