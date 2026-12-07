using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Sectors.DTOs;

namespace BrilliantSystem.Application.Features.Sectors.Queries.GetAllSectors
{
    public record GetAllSectorsQuery : IQuery<PagedResult<SectorDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
