using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.CashTransactions.Queries.GetCashTransactionById
{
    public record GetCashTransactionByIdQuery(Guid Id) : IQuery<CashTransactionDto>;
}
