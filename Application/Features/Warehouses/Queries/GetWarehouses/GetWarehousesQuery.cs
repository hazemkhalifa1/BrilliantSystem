using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Warehouses.Dtos;

namespace BrilliantSystem.Application.Features.Warehouses.Queries;

public sealed class GetWarehousesQuery : IQuery<IReadOnlyList<WarehouseDto>>
{
    public string? Search { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}
