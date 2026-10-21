/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Advances.Dtos
{
    public class AdvanceDto
    {
        public Guid Id { get; set; }
        public int AdvanceNum { get; set; }
        public decimal Amount { get; set; }
        public string EmployeeName { get; set; } = null!;
        public DateOnly Date { get; set; }
        public string Description { get; set; } = null!;
        public int DocNum { get; set; }
        public AdvanceStutas AdvanceStutas { get; set; }
        public List<CashTransaction> CashTransactions { get; set; } = new List<CashTransaction>();
        public Guid CashId { get; set; }
        public string CashName { get; set; } = null!;

        public static Expression<Func<Advance, AdvanceDto>> ToDto =>
            a => new AdvanceDto
            {
                Id = a.Id,
                AdvanceNum = a.AdvanceNum,
                Amount = a.Amount,
                EmployeeName = a.EmployeeName,
                Date = a.Date,
                Description = a.Description,
                DocNum = a.DocNum,
                AdvanceStutas = a.AdvanceStutas,
                CashId = a.CashId,
                CashName = a.Cash.Name
            };
    }
}

