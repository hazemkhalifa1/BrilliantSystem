namespace BrilliantSystem.Web.Models;

public class ContractRenewDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public DateOnly RenewDate { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string RenewContractFilePath { get; set; } = string.Empty;
}
