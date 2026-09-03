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
        public string DocNum { get; set; } = null!;
        public TransactionType TransactionType { get; set; }
        public Guid CashId { get; set; }
        public Guid AccountId { get; set; }
        public List<CashTransactionMonetaryCategoryDto> CashTransactionMonetaryCategories { get; set; } = new List<CashTransactionMonetaryCategoryDto>();
    }

    public class CashTransactionMonetaryCategoryDto
    {
        public Guid MonetaryCategoryId { get; set; }
        public decimal Category { get; set; }
        public int Amount { get; set; }
    }
}
