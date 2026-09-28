namespace BrilliantSystem.Web.Models;

public class ExitPermitSaveRequest
{
    public DateOnly ExitPermitDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public int Type { get; set; }
    public int Houers { get; set; } = 1;
    public string Notes { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
}
