using BrilliantSystem.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Domain.Entities
{
    public class WorkflowStep : BaseEntity
    {
        public Guid WorkflowId { get; set; }

        public int Order { get; set; }

        public ApprovalTargetType TargetType { get; set; }

        public Guid? RoleId { get; set; }
        public Guid? DepartmentId { get; set; }

        public Guid? UserId { get; set; }

        public Workflow Workflow { get; set; } = null!;
        public Department Department { get; set; } = null!;
        public IdentityRole<Guid>? Role { get; set; }

        public ApplicationUser? User { get; set; }
    }
}