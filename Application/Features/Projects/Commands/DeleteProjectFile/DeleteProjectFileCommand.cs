using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Projects.Commands;

/// <summary>
/// Removes a single attachment from a project. Returns the stored relative
/// path so the API layer can delete the physical file from disk.
/// </summary>
public sealed class DeleteProjectFileCommand : ICommand<string>
{
    public Guid ProjectId { get; set; }

    public int FileId { get; set; }
}
