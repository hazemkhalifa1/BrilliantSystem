namespace BrilliantSystem.Web.Models;

public class CustomerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? TaxCardDocument { get; set; }
    public string? CommercialRegisterDocument { get; set; }
    public string? VatCertificateDocument { get; set; }
    public string? ManufacturingCertificateDocument { get; set; }
    public List<ContactPersonDto> ContactPeople { get; set; } = new();

    public ContactPersonDto? PrimaryContact => ContactPeople.FirstOrDefault();
    public string PhoneNumber => PrimaryContact?.PhoneNumber ?? string.Empty;
    public string Email => PrimaryContact?.Email ?? string.Empty;
}

public class ContactPersonDto
{
    public string? Name { get; set; }
    public string? Title { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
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
