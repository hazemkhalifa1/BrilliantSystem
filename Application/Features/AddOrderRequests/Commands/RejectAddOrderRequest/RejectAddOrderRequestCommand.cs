using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.RejectAddOrderRequest
{
    public record RejectAddOrderRequestCommand : ICommand<bool>
    {
        public Guid RequestId { get; set; }
        public Guid UserId { get; set; }
        public string RoleName { get; set; } = null!;
        public string? Comment { get; set; }
    }
}