using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.CashTransactions.Commands.CreateCashTransaction
{
    public record CreateCashTransactionCommand : ICommand<bool>
    {
        public decimal Amount { get; set; }
        public string Description { get; set; } = null!;
        public DateOnly Date { get; set; }
        public Guid UserId { get; set; }
        public int? DocNum { get; set; }
        public TransactionType TransactionType { get; set; }
        public Guid CashId { get; set; }
        public Guid AccountId { get; set; }
    }
}
