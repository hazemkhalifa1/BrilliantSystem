using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Projects.Commands;

namespace BrilliantSystem.Application.Features.BOQRequests.Commands.AcceptBOQRequest
{
    public class AcceptBOQRequestCommand : ICommand<bool>
    {
        public Guid RequestId { get; set; }
        public Guid EmployeeId { get; set; }
        public string CustomerName { get; set; } = null!;
        public List<ProjectFileInput>? ProjectFiles { get; set; } = new List<ProjectFileInput>();
        public string RoleName { get; set; } = null!;
        public string? Comment { get; set; }
    }
}
