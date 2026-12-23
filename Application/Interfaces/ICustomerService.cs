using BrilliantSystem.Application.Features.Common.Dtos;
using Microsoft.AspNetCore.Http;

namespace BrilliantSystem.Application.Interfaces
{
    public interface ICustomerService
    {
        public Task<Guid> CreateCustomerAsync(string customerName, string customerAddress, IFormFile? TaxCardDocument = null, IFormFile? CommercialRegisterDocument = null, IFormFile? VatCertificateDocument = null, IFormFile? ManufacturingCertificateDocument = null, List<ContactPersonDto>? contactPeople = null, CancellationToken cancellationToken = default);
    }
}
