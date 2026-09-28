using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ExitPermits.Dtos;

namespace BrilliantSystem.Application.Features.ExitPermits.Queries.GetExitPermitById
{
    public record GetExitPermitByIdQuery(Guid Id) : IQuery<ExitPermitDto>;
}
