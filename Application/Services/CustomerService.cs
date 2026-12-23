using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Customers.Commands;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateCustomerCommandHandler> _logger;
        private readonly IAccountService _accounService;

        public CustomerService(IUnitOfWork unitOfWork, ILogger<CreateCustomerCommandHandler> logger, IAccountService accounService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _accounService = accounService;
        }

        public async Task<Guid> CreateCustomerAsync(string customerName, string customerAddress, IFormFile? TaxCardDocument = null, IFormFile? CommercialRegisterDocument = null, IFormFile? VatCertificateDocument = null, IFormFile? ManufacturingCertificateDocument = null, List<ContactPersonDto>? contactPeople = null, CancellationToken cancellationToken = default)
        {
            var customer = new Customer
            {
                Name = customerName,
                Address = customerAddress,
                ContactPeople = contactPeople.Select(p => new ContactPerson
                {
                    Name = p.Name,
                    Title = p.Title,
                    PhoneNumber = p.PhoneNumber,
                    Email = p.Email
                }).ToList()
            };

            if (TaxCardDocument is not null)
                customer.TaxCardDocument = DocumentSetting.UploadFile(TaxCardDocument, customerName);

            if (CommercialRegisterDocument is not null)
                customer.CommercialRegisterDocument = DocumentSetting.UploadFile(CommercialRegisterDocument, customerName);

            if (VatCertificateDocument is not null)
                customer.VatCertificateDocument = DocumentSetting.UploadFile(VatCertificateDocument, customerName);

            if (ManufacturingCertificateDocument is not null)
                customer.ManufacturingCertificateDocument = DocumentSetting.UploadFile(ManufacturingCertificateDocument, customerName);

            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);

            try
            {

                // TR
                customer.TRAccountId = await _accounService.CreateAccountAsync(311, customer.Name, 4, true, AccountType.Assets, cancellationToken);

                // WIP
                customer.WIPAccountId = await _accounService.CreateAccountAsync(511, customer.Name, 4, true, AccountType.Assets, cancellationToken);

                // Advance Payments from Customers
                customer.AdvancePaymentAccountId = await _accounService.CreateAccountAsync(312, customer.Name, 4, true, AccountType.Liabilities, cancellationToken);

                await _unitOfWork.Repository<Customer>().AddAsync(customer, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await trans.CommitAsync(cancellationToken);
                return customer.Id;
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);

                if (customer.TaxCardDocument is not null)
                    DocumentSetting.DeleteFile(customer.TaxCardDocument);

                if (customer.CommercialRegisterDocument is not null)
                    DocumentSetting.DeleteFile(customer.CommercialRegisterDocument);

                if (customer.VatCertificateDocument is not null)
                    DocumentSetting.DeleteFile(customer.VatCertificateDocument);

                if (customer.ManufacturingCertificateDocument is not null)
                    DocumentSetting.DeleteFile(customer.ManufacturingCertificateDocument);

                await trans.RollbackAsync(cancellationToken);

                throw;

            }
        }
    }
}
