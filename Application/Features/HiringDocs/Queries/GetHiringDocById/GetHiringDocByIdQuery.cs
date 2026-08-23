using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocs.Dtos;

namespace BrilliantSystem.Application.Features.HiringDocs.Queries.GetHiringDocById
{
    public record GetHiringDocByIdQuery(Guid Id) : IQuery<HiringDocDto>;
}
