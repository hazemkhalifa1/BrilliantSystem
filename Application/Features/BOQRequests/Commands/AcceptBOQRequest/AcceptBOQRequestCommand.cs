using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.BOQRequests.Commands.AcceptBOQRequest
{
    public class AcceptBOQRequestCommand : ICommand<bool>
    {
        public Guid RequestId { get; set; }
        public Guid EmployeeId { get; set; }
        public string RoleName { get; set; } = null!;
        public string? Comment { get; set; }
    }
}
