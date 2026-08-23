using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Warehouses.Dtos;

namespace BrilliantSystem.Application.Features.Warehouses.Commands;

public sealed class UpdateWarehouseCommand : ICommand<WarehouseDetailsDto>
{
    public Guid Id { get; set; }
    public List<ProductWarehouseCommandForWarehouseDto> ProductWarehouseDtos { get; set; } = new List<ProductWarehouseCommandForWarehouseDto>();
    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;
}
