namespace BrilliantSystem.Web.Models;

public class ExitPermitSaveRequest
{
    public DateOnly ExitPermitDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public int Type { get; set; }
    public double Houers { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
}
