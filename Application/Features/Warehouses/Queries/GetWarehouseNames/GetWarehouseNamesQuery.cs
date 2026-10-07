using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.Warehouses.Queries.GetWarehouseNames
{
    public record GetWarehouseNamesQuery : IQuery<List<ItemNameDto>>;
}
