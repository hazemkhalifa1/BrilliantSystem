using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Customers.Responses;

public class CustomerResponse
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string? TaxCardDocument { get; set; }

    public string? CommercialRegisterDocument { get; set; }

    public string? VatCertificateDocument { get; set; }

    public string? ManufacturingCertificateDocument { get; set; }

    public List<ContactPersonDto> ContactPeople { get; set; } = new();

    public static Expression<Func<Customer, CustomerResponse>> MapToResponse =>
        c => new CustomerResponse
        {
            Id = c.Id.ToString(),
            Name = c.Name,
            Address = c.Address,
            TaxCardDocument = c.TaxCardDocument,
            CommercialRegisterDocument = c.CommercialRegisterDocument,
            VatCertificateDocument = c.VatCertificateDocument,
            ManufacturingCertificateDocument = c.ManufacturingCertificateDocument,
            ContactPeople = c.ContactPeople.Select(p => new ContactPersonDto
            {
                Name = p.Name,
                Title = p.Title,
                PhoneNumber = p.PhoneNumber,
                Email = p.Email
            }).ToList()
        };
}
