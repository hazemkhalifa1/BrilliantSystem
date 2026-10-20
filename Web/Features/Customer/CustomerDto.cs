namespace BrilliantSystem.Web.Models;

public class CustomerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

/// <summary>
/// Mirrors Application.Features.Customers.Responses.CustomerResponse (GET api/Customers/{id}).
/// </summary>
public class CustomerDetailsDto
{
    public CustomerDto Customer { get; set; } = new();
    public List<CashTransactionDto> CustomerCashTransaction { get; set; } = new();
}

/// <summary>
/// Mirrors Application.Features.Common.Dtos.ItemNameDto (GET api/Customers/names).
/// </summary>
public class CustomerNameDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
