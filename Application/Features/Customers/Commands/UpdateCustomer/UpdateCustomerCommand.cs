using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Customers.Responses;
using Microsoft.AspNetCore.Http;

namespace BrilliantSystem.Application.Features.Customers.Commands;

public sealed class UpdateCustomerCommand : ICommand<bool>
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public IFormFile? TaxCardDocument { get; set; }
    public IFormFile? CommercialRegisterDocument { get; set; }
    public IFormFile? VatCertificateDocument { get; set; }
    public IFormFile? ManufacturingCertificateDocument { get; set; }

    public List<ContactPersonDto> ContactPeople { get; set; } = new();
}
