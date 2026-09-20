using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Workflows.Dtos
{
    public class WorkflowStepDto
    {
        public Guid Id { get; set; }
        public int Order { get; set; }
        public ApprovalTargetType TargetType { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? RoleId { get; set; }
        public Guid? UserId { get; set; }
        public string? DepartmentName { get; set; }
        public string? RoleName { get; set; }
        public string? UserName { get; set; }
    }
}