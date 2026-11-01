using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class WorkflowService(ApiClient api)
{
    public Task<PagedDto<WorkflowDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<WorkflowDto>>($"Workflow?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<WorkflowDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<WorkflowDto>($"Workflow/{id}", ct);

    public Task CreateAsync(CreateWorkflowRequest req, CancellationToken ct = default)
        => api.PostAsync<CreateWorkflowRequest, bool>("Workflow", req, ct);

    public async Task<int> GetCountAsync(CancellationToken ct = default)
    => await api.GetAsync<int?>("Workflow/count", ct) ?? 0;

    public Task UpdateAsync(Guid id, UpdateWorkflowRequest req, CancellationToken ct = default)
        => api.PutAsync<UpdateWorkflowRequest, bool>($"Workflow/{id}", req, ct);

}

public class WorkflowDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RequestType { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<WorkflowStepDto> WorkflowStepDtos { get; set; } = new();
}

public class WorkflowStepDto
{
    public Guid Id { get; set; }
    public int Order { get; set; }
    public int TargetType { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? RoleId { get; set; }
    public Guid? UserId { get; set; }
    public string? DepartmentName { get; set; }
    public string? RoleName { get; set; }
    public string? UserName { get; set; }
}

public class CreateWorkflowRequest
{
    public string Name { get; set; } = string.Empty;
    public int RequestType { get; set; }
    public List<CreateWorkflowStepRequest> WorkflowStepCommands { get; set; } = new();
}

public class CreateWorkflowStepRequest
{
    public int Order { get; set; }
    public int TargetType { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? RoleId { get; set; }
    public Guid? UserId { get; set; }
}

public class UpdateWorkflowRequest
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RequestType { get; set; }
    public List<UpdateWorkflowStepRequest> WorkflowStepCommands { get; set; } = new();
}

public class UpdateWorkflowStepRequest
{
    public Guid Id { get; set; }
    public int Order { get; set; }
    public int TargetType { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? RoleId { get; set; }
    public Guid? UserId { get; set; }
}