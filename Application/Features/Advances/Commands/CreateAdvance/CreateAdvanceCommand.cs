/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Advances.Commands.CreateAdvance
{
    public record CreateAdvanceCommand : ICommand<bool>
    {
        public decimal Amount { get; set; }
        public string EmployeeName { get; set; } = null!;
        public int? DocNum { get; set; }
        public string Description { get; set; } = null!;
        public DateOnly Date { get; set; }
        public Guid CashId { get; set; }
    }
}

