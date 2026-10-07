using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.CancelAddOrder
{
    public record CancelAddOrderCommand : ICommand<bool>
    {
        public Guid AddOrderId { get; set; }
        public Guid UserId { get; set; }
    }
}