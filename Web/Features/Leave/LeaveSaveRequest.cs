namespace BrilliantSystem.Web.Models;

public class LeaveSaveRequest
{
    public DateOnly LeaveDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly ToDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public int Reason { get; set; }
    public decimal Days { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
}
