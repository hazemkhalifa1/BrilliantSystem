using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Projects.Responses;

namespace BrilliantSystem.Application.Features.Projects.Queries;

public sealed class GetProjectByIdQuery : IQuery<ProjectResponse>
{
    public Guid Id { get; set; }
}