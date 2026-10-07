namespace BrilliantSystem.Web.Services;

public class RequestDto
{
    public Guid Id { get; set; }
    public int RequestType { get; set; }
    public Guid RequestedById { get; set; }
    public string RequestedByName { get; set; } = string.Empty;
public int Status { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public WorkflowInstanceDto? WorkflowInstance { get; set; }
}
