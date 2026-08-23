using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.BankAccounts.Dtos
{
    public class BankAccountDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public Guid BankId { get; set; }
        public string BankName { get; set; } = string.Empty;
        public int Accountcode { get; set; }
        public string AccountName { get; set; } = string.Empty;

        public static Expression<Func<BankAccount, BankAccountDto>> FromEntity =>
            ba => new BankAccountDto
            {
                Id = ba.Id,
                Name = ba.Name,
                Balance = ba.Balance,
                BankId = ba.BankId,
                BankName = ba.Bank != null ? ba.Bank.Name : string.Empty,
                Accountcode = ba.Account != null ? ba.Account.Code : 0,
                AccountName = ba.Account != null ? ba.Account.Name : string.Empty,
            };
    }
}