namespace BrilliantSystem.Web.Models;

public class BankAccountSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public Guid BankId { get; set; }
}
