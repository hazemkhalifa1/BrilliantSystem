using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Workflows.Commands.UpdateWorkflow
{
    public record UpdateWorkflowCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;

        public RequestType RequestType { get; set; }

        public List<UpdateWorkflowStepCommand> WorkflowStepCommands { get; set; } = new List<UpdateWorkflowStepCommand>();
    }

    public record UpdateWorkflowStepCommand
    {
        public Guid Id { get; set; }
        public int Order { get; set; }
        public ApprovalTargetType TargetType { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? RoleId { get; set; }
        public Guid? UserId { get; set; }
    }
}
