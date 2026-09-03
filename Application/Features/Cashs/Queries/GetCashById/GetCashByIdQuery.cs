using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Cashs.Dto;

namespace BrilliantSystem.Application.Features.Cashs.Queries.GetCashById
{
    public record GetCashByIdQuery(Guid Id) : IQuery<CashDto>;
}
