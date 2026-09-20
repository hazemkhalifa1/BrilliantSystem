using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class Workflow : BaseEntity
    {
        public string Name { get; set; } = null!;

        public RequestType RequestType { get; set; }

        public ICollection<WorkflowStep> Steps { get; set; }
            = new List<WorkflowStep>();
    }
}