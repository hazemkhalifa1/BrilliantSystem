using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Projects.Dtos;

namespace BrilliantSystem.Application.Features.Projects.Queries.GetProjectNames
{
    public record GetProjectNamesQuery : IQuery<List<ProjectNameDto>>;
}
