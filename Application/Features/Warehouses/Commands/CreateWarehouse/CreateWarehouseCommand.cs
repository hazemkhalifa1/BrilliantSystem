using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Warehouses.Dtos;

namespace BrilliantSystem.Application.Features.Warehouses.Commands;

public sealed class CreateWarehouseCommand : ICommand<WarehouseDetailsDto>
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public List<ProductWarehouseCommandForWarehouseDto> productWarehouses { get; set; } = new List<ProductWarehouseCommandForWarehouseDto>();
}
