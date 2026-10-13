using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Projects.Commands;

public sealed class DeleteProjectCommand : ICommand<bool>
{
    public Guid Id { get; set; }
}