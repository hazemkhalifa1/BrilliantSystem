using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Customers.Responses;
using Microsoft.AspNetCore.Http;

namespace BrilliantSystem.Application.Features.Customers.Commands;

public sealed class CreateCustomerCommand : ICommand<bool>
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public IFormFile TaxCardDocument { get; set; } = null!;
    public IFormFile CommercialRegisterDocument { get; set; } = null!;
    public IFormFile VatCertificateDocument { get; set; } = null!;
    public IFormFile? ManufacturingCertificateDocument { get; set; }
    public List<ContactPersonDto> ContactPeople { get; set; } = new();
}
