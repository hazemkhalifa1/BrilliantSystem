using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocTypes.Dtos;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Queries.GetHiringDocTypeById
{
    public record GetHiringDocTypeByIdQuery(Guid Id) : IQuery<HiringDocTypeDto>;
}
