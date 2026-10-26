namespace BrilliantSystem.Web.Models;

public class ExitPermitDto
{
    public Guid Id { get; set; }
    public Guid? RequestId { get; set; }
    public DateOnly ExitPermitDate { get; set; }
    public int Type { get; set; }
    public int Stutas { get; set; }
    public double Houers { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
}
