namespace BrilliantSystem.Web.Services;

public class WorkflowInstanceDto
{
    public Guid Id { get; set; }
    public Guid WorkflowId { get; set; }
    public string WorkflowName { get; set; } = string.Empty;
    public int Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<WorkflowInstanceStepDto> Steps { get; set; } = new();
}
