/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Advances.Commands.UpdateAdvance
{
    public record UpdateAdvanceCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public string EmployeeName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateOnly Date { get; set; }
        public Guid CashId { get; set; }
    }
}

