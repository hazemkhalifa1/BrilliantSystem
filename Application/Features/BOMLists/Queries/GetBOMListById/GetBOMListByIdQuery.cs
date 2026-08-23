using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BOMLists.Dtos;

namespace BrilliantSystem.Application.Features.BOMLists.Queries.GetBOMListById
{
    public record GetBOMListByIdQuery(Guid Id) : IQuery<BOMListDto>;
}
