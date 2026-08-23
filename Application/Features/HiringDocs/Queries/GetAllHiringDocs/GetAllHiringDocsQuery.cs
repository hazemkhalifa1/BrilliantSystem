using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocs.Dtos;

namespace BrilliantSystem.Application.Features.HiringDocs.Queries.GetAllHiringDocs
{
    public record GetAllHiringDocsQuery : IQuery<List<HiringDocDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
