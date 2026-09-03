using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Advances.Dtos;

namespace BrilliantSystem.Application.Features.Advances.Query.GetAdvancyById
{
    public record GetAdvanceByIdQuery(Guid Id) : IQuery<AdvanceDto>;
}
