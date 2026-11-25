using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.BOQRequests.Commands.CreateBOQRequest
{
    public record CreateBOQRequestCommand : ICommand<bool>
    {
        public Guid SalesDataId { get; set; }
        public Guid EmployeeId { get; set; }
        public string? Description { get; set; }
    }
}
