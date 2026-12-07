using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Sectors.DTOs;

namespace BrilliantSystem.Application.Features.Sectors.Queries.GetSectorById
{
    public record GetSectorByIdQuery : IQuery<SectorDto>
    {
        public Guid Id { get; set; }
    }
}
