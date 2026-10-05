using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.CancelManufacturingOrderRequest
{
    public record CancelManufacturingOrderRequestCommand : ICommand<bool>
    {
        public Guid ManufactoringOrderId { get; set; }
        public Guid UserId { get; set; }
    }
}
