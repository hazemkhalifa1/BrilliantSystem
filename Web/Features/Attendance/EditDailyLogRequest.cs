namespace BrilliantSystem.Web.Models;

public class EditDailyLogRequest
{
    public Guid Id { get; set; }
    public Guid? EmployeeId { get; set; }
    public int EmployeeCode { get; set; }
    public DateOnly? Date { get; set; }
    public DateTime? TimeIn { get; set; } = null;
    public DateTime? TimeOut { get; set; } = null;
    public TimeSpan TotalLate { get; set; }
    public TimeSpan TotalOverTime { get; set; }
    public int Status { get; set; }
    public string Notes { get; set; } = string.Empty;
}
