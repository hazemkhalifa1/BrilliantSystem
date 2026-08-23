using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Warehouses.Dtos;

namespace BrilliantSystem.Application.Features.Warehouses.Queries;

public sealed class GetWarehouseByIdQuery : IQuery<WarehouseDetailsDto>
{
    public Guid Id { get; set; }
    public List<ProductWarehouseQueryForWarehouseDto> productWarehouseDtos { get; set; } = new List<ProductWarehouseQueryForWarehouseDto>();
}
