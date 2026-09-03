using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.JournalEntries.Dtos;

namespace BrilliantSystem.Application.Features.JournalEntries.Queries.GetAllJournalEntry
{
    public record GetAllJournalEntryQuery : IQuery<PagedResult<JournalEntryDto>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string Search { get; set; } = "";

    }
}
