using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class WorkflowInstance : BaseEntity
    {
        public Guid RequestId { get; set; }

        public Guid WorkflowId { get; set; }

        public WorkflowInstanceStatus Status { get; set; }

        public DateTime StartedAt { get; set; } = DateTime.Now;

        public DateTime? CompletedAt { get; set; }

        public Request Request { get; set; } = null!;

        public Workflow Workflow { get; set; } = null!;

        public ICollection<WorkflowInstanceStep> Steps { get; set; }
            = new List<WorkflowInstanceStep>();
    }
}