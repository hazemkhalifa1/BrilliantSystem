using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.JournalEntries.Dtos;

namespace BrilliantSystem.Application.Features.JournalEntries.Queries.GetJournalLines
{
    public record GetJournalLinesQuery : IQuery<PagedResult<JournalLineResultDto>>
    {
        public string Search { get; set; } = "";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}
