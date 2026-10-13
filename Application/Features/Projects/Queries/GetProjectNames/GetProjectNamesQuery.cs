using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.Projects.Queries.GetProjectNames
{
    public record GetProjectNamesQuery : IQuery<List<ItemNameDto>>;
}
