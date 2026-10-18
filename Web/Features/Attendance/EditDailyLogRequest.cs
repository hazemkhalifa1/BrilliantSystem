namespace BrilliantSystem.Web.Models;

public class EditDailyLogRequest
{
    public Guid Id { get; set; }
    public Guid? EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public DateOnly? Date { get; set; }
    public int Status { get; set; }
    public string Notes { get; set; } = string.Empty;
}
