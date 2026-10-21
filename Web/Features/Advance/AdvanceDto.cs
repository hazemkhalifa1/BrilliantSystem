/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
namespace BrilliantSystem.Web.Models;

public class AdvanceDto
{
    public Guid Id { get; set; }
    public int AdvanceNum { get; set; }
    public decimal Amount { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public int DocNum { get; set; }
    public int AdvanceStutas { get; set; }
    public Guid CashId { get; set; }
    public string CashName { get; set; } = string.Empty;
    public List<AdvanceCashTransactionDto> CashTransactions { get; set; } = new();
}
