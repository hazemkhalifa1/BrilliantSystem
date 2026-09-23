using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class WorkflowInstanceStep : BaseEntity
    {
        public Guid WorkflowInstanceId { get; set; }
        public Guid WorkflowStepId { get; set; }
        public int Order { get; set; }
        public ApprovalTargetType TargetType { get; set; }
        public Guid? AssignedUserId { get; set; }
        public Guid? AssignedDepartmentId { get; set; }
        public Guid? ActionedUserId { get; set; }
        public WorkflowInstanceStepStatus Status { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? ActionedAt { get; set; }
        public string? Comment { get; set; }
        public WorkflowInstance WorkflowInstance { get; set; } = null!;
        public WorkflowStep WorkflowStep { get; set; } = null!;
        public Department? AssignedDepartment { get; set; }
        public ApplicationUser? ActionedUser { get; set; }
        public ApplicationUser? AssignedUser { get; set; }
    }
}