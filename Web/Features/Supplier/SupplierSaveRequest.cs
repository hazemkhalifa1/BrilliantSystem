namespace BrilliantSystem.Web.Models;

public class SupplierSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int SupplierType { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
