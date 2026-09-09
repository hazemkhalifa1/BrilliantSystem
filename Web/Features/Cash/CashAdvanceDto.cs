namespace BrilliantSystem.Web.Models;

public class CashAdvanceDto
{
    public Guid Id { get; set; }
    public int AdvanceNum { get; set; }
    public int DocNum { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
}