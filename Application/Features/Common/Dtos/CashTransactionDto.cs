using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Common.Dtos
{
    public class CashTransactionDto
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = null!;
        public DateOnly Date { get; set; }
        public string DocNum { get; set; } = null!;
        public TransactionType TransactionType { get; set; }
        public Guid CashId { get; set; }
        public Guid AccountId { get; set; }
        public string CashName { get; set; } = null!;
        public string AccountName { get; set; } = null!;

        public static Expression<Func<CashTransaction, CashTransactionDto>> ToDto =>
            ct => new CashTransactionDto
            {
                Id = ct.Id,
                Amount = ct.Amount,
                Description = ct.Description,
                Date = ct.Date,
                DocNum = ct.DocNum,
                TransactionType = ct.TransactionType,
                CashId = ct.CashId,
                AccountId = ct.AccountId,
                CashName = ct.Cash.Name,
                AccountName = ct.Account.Name
            };
    }
}