/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Advances.Commands.CompleteAdvance
{
    public record CompleteAdvanceCommand : ICommand<bool>
    {
        public Guid UserId { get; set; }
        public Guid Id { get; set; }
        public List<CompleteCashTransactionInputDto> CashTransactionDtos { get; set; } = new List<CompleteCashTransactionInputDto>();

    }
}

