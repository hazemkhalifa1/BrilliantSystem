/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
namespace BrilliantSystem.Web.Models;

public class CompleteCashTransactionDto
{
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public int TransactionType { get; set; }
    public Guid AccountId { get; set; }
    public string AccountName { get; set; } = string.Empty;
}
