using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Cashs.Dto
{
    public class CashDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Balance { get; set; }
        public Guid AccountId { get; set; }
        public List<MonetaryCategoryDto> MonetaryCategories { get; set; } = new List<MonetaryCategoryDto>();
        public List<CashTransactionDto> CashTransactions { get; set; } = new List<CashTransactionDto>();
        public List<CashAdvanceDto> Advances { get; set; } = new List<CashAdvanceDto>();

        public static Expression<Func<Cash, CashDto>> FromEntity =>
            e => new CashDto
            {
                Id = e.Id,
                Name = e.Name,
                Balance = e.Balance,
                AccountId = e.AccountId,
                MonetaryCategories = e.MonetaryCategories.Select(m => new MonetaryCategoryDto { Id = m.Id, Category = m.Category, Balance = m.Amount }).ToList(),
                CashTransactions = e.CashTransactions.OrderByDescending(ct => ct.Date).Select(ct => new CashTransactionDto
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
                    AccountName = ct.Account.Name,
                }).ToList(),
                Advances = e.Advances
                    .Where(a => a.AdvanceStutas == AdvanceStutas.Pending)
                    .Select(a => new CashAdvanceDto
                    {
                        Id = a.Id,
                        EmployeeName = a.EmployeeName,
                        DocNum = a.DocNum,
                        Amount = a.Amount,
                        Date = a.Date,
                        AdvanceNum = a.AdvanceNum,
                    }).ToList(),
            };
    }

    public class CashAdvanceDto
    {
        public Guid Id { get; set; }
        public int AdvanceNum { get; set; }
        public int DocNum { get; set; }
        public string EmployeeName { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateOnly Date { get; set; }
    }
}
