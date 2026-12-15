using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.Brands.Queries.GetBrandNames
{
    public record GetBrandNamesQuery(Guid? SectorId = null) : IQuery<List<ItemNameDto>>;
}
