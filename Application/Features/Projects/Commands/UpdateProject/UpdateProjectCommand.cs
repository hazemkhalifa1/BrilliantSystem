using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Projects.Responses;

namespace BrilliantSystem.Application.Features.Projects.Commands;

public sealed class UpdateProjectCommand : ICommand<ProjectResponse>
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }
}