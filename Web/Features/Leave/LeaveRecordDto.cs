namespace BrilliantSystem.Web.Models;

public class LeaveRecordDto
{
    public Guid Id { get; set; }
    public Guid? RequestId { get; set; }
    public Guid EmployeeId { get; set; }
    public DateOnly LeaveDate { get; set; }
    public DateOnly ToDate { get; set; }
    public int Stutas { get; set; }
    public string Reason { get; set; } = string.Empty;
    public decimal Days { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
}
