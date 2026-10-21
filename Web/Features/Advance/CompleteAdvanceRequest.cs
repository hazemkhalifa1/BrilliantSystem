/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
namespace BrilliantSystem.Web.Models;

public class CompleteAdvanceRequest
{
    public Guid UserId { get; set; }
    public Guid Id { get; set; }
    public List<CompleteCashTransactionDto> CashTransactionDtos { get; set; } = new();
}
