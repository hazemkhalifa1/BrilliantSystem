/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
namespace BrilliantSystem.Web.Models;

public class AdvanceSaveRequest
{
    public decimal Amount { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public Guid CashId { get; set; }
    public int? DocNum { get; set; }
}
