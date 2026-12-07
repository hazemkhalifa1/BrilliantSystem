using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Customers.Commands;

public sealed class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateCustomerCommandHandler> _logger;
    private readonly IAccountService _accounService;
    public CreateCustomerCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateCustomerCommandHandler> logger, IAccountService accounService)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _accounService = accounService;
    }

    public async Task<bool> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var requestEmails = request.ContactPeople.Select(r => r.Email).ToList();

        if (await _unitOfWork.Repository<Customer>().ExistsAsync(
                c => c.ContactPeople.Any(cp => requestEmails.Contains(cp.Email)), cancellationToken))
        {
            _logger.LogWarning("Attempted to create a customer with a duplicate email.");
            throw new ConflictException($"Attempted to create a customer with a duplicate email.");
        }



        var customer = new Customer
        {
            Name = request.Name,
            Address = request.Address,
            ContactPeople = request.ContactPeople.Select(p => new ContactPerson
            {
                Name = p.Name,
                Title = p.Title,
                PhoneNumber = p.PhoneNumber,
                Email = p.Email
            }).ToList()
        };

        if (request.TaxCardDocument is not null)
            customer.TaxCardDocument = DocumentSetting.UploadFile(request.TaxCardDocument, request.Name);

        if (request.CommercialRegisterDocument is not null)
            customer.CommercialRegisterDocument = DocumentSetting.UploadFile(request.CommercialRegisterDocument, request.Name);

        if (request.VatCertificateDocument is not null)
            customer.VatCertificateDocument = DocumentSetting.UploadFile(request.VatCertificateDocument, request.Name);

        if (request.ManufacturingCertificateDocument is not null)
            customer.ManufacturingCertificateDocument = DocumentSetting.UploadFile(request.ManufacturingCertificateDocument, request.Name);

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
        return true;
    }
}
