using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Workflows.Commands.CreateWorkflow
{
    public record CreateWorkflowCommand : ICommand<bool>
    {
        public string Name { get; set; } = null!;

        public RequestType RequestType { get; set; }

        public List<CreateWorkflowStepCommand> WorkflowStepCommands { get; set; } = new List<CreateWorkflowStepCommand>();
    }

    public record CreateWorkflowStepCommand
    {
        public int Order { get; set; }
        public ApprovalTargetType TargetType { get; set; }
        public Guid? RoleId { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? UserId { get; set; }
    }
}
