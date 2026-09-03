namespace BrilliantSystem.Web.Models;

public class BankAccountDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public Guid BankId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public int AccountCode { get; set; }
    public string AccountName { get; set; } = string.Empty;
}
