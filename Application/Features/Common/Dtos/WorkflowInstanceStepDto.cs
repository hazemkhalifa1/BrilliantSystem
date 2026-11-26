using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Common.Dtos
{
    public class WorkflowInstanceStepDto
    {
        public Guid Id { get; set; }

        public int Order { get; set; }

        public Guid? ActionedUserId { get; set; }
        public Guid? AssignedUserId { get; set; }

        public string? ActionedUserName { get; set; }
        public string? AssignedUserName { get; set; }

        public ApprovalTargetType TargetType { get; set; }

        public WorkflowInstanceStepStatus Status { get; set; }

        public DateTime? StartedAt { get; set; }

        public DateTime? ActionedAt { get; set; }

        public string? Comment { get; set; }

        /// <summary>Relative URL (under /uploads) of the document attached to the decision.</summary>
        public string? AttachmentUrl { get; set; }

        /// <summary>Original name of the attached document.</summary>
        public string? AttachmentFileName { get; set; }
    }
}