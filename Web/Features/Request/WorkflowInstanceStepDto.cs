namespace BrilliantSystem.Web.Services;

public class WorkflowInstanceStepDto
{
    public Guid Id { get; set; }
    public int Order { get; set; }
public Guid? ActionedUserId { get; set; }
    public Guid? AssignedUserId { get; set; }
    public string? ActionedUserName { get; set; }
    public string? AssignedUserName { get; set; }
    public int TargetType { get; set; }
    public int Status { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? ActionedAt { get; set; }
    public string? Comment { get; set; }
    public string? AttachmentUrl { get; set; }
    public string? AttachmentFileName { get; set; }
}