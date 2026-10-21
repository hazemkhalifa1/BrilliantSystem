/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Advances.Commands.CompleteAdvance
{
    public class CompleteCashTransactionInputDto
    {
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public TransactionType TransactionType { get; set; }
        public Guid AccountId { get; set; }
        public string AccountName { get; set; } = string.Empty;
    }
}

