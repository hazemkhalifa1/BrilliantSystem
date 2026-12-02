namespace BrilliantSystem.Web.Models;

public class SupplierDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int SupplierType { get; set; }
    public decimal Amount { get; set; }
}

/// <summary>
/// Mirrors Application.Features.Common.Dtos.ItemNameDto (GET api/Suppliers/names).
/// </summary>
public class SupplierNameDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
