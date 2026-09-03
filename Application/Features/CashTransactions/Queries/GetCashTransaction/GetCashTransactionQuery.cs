using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.CashTransactions.Queries.GetCashTransaction
{
    public class GetCashTransactionQuery : IQuery<List<CashTransactionDto>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string Search { get; set; } = null!;
    }
}
