using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class Request : BaseEntity
    {
        public RequestType RequestType { get; set; }

        public Guid RequestedById { get; set; }

        public Guid? WorkflowInstanceId { get; set; }

        public RequestStatus Status { get; set; }

        public string? Description { get; set; }

        public Employee RequestedBy { get; set; } = null!;

        public WorkflowInstance WorkflowInstance { get; set; } = null!;
    }
}
