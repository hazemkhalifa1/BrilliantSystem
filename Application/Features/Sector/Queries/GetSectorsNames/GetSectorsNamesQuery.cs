using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.Sectors.Queries.GetSectorsNames
{
    public record GetSectorsNamesQuery() : IQuery<List<ItemNameDto>>;
}
