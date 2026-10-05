using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.CreateManufacturingOrderRequest
{
    public record CreateManufacturingOrderRequestCommand : ICommand<bool>
    {
        public Guid EmployeeId { get; set; }
        public Guid BOMListId { get; set; }
        public int Quantity { get; set; }
        public DateOnly? PlannedDate { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}