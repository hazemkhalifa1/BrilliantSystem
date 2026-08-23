using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Banks.Dtos
{
    public class BankDto
    {
        public Guid Id { get; set; }
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid AccountId { get; set; }

        public static Expression<Func<Bank, BankDto>> FromEntity =>
            b => new BankDto
            {
                Id = b.Id,
                Code = b.Account != null ? b.Account.Code : 0,
                Name = b.Name,
                AccountId = b.AccountId
            };
    }
}