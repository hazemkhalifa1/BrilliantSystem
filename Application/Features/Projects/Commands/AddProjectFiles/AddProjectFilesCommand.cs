using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Projects.Responses;

namespace BrilliantSystem.Application.Features.Projects.Commands;

public sealed class AddProjectFilesCommand : ICommand<ProjectResponse>
{
    public Guid ProjectId { get; set; }

    public List<ProjectFileInput> Files { get; set; } = new();
}

public sealed class ProjectFileInput
{
    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;
}
