using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ManufacturingOrders.Dtos;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Commands.UpdateManufacturingOrder
{
    public record UpdateManufacturingOrderCommand : ICommand<ManufacturingOrderDto>
    {
        public Guid Id { get; set; }
        public Guid BOMListId { get; set; }
        public int Quantity { get; set; }
        public DateOnly? PlannedDate { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}