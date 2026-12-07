using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Customers.Commands;

public sealed class UpdateCustomerCommandHandler : ICommandHandler<UpdateCustomerCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateCustomerCommandHandler> _logger;

    public UpdateCustomerCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateCustomerCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Repository<Customer>()
                .Query(c => c.Id == request.Id)
                .SingleOrDefaultAsync(cancellationToken);
        if (customer is null)
        {
            _logger.LogError("Customer with id : {id} is not found", request.Id);
            throw new NotFoundException($"Customer with id : {request.Id} is not found");
        }

        var requestEmails = request.ContactPeople.Select(r => r.Email).ToList();

        if (await _unitOfWork.Repository<Customer>().ExistsAsync(
                c => c.ContactPeople.Any(cp => requestEmails.Contains(cp.Email) && c.Id != request.Id), cancellationToken))
        {
            _logger.LogWarning("Attempted to create a customer with a duplicate email.");
            throw new ConflictException("Attempted to create a customer with a duplicate email.");
        }

        if (customer.Name != request.Name)
        {
            customer.Name = request.Name;

            // Trade Receivables Account
            var TRAcc = await _unitOfWork.Repository<Account>().Query(a => a.Id == customer.TRAccountId).FirstOrDefaultAsync(cancellationToken);
            if (TRAcc is null)
            {
                _logger.LogError("Trade Receivable for Customer with id : {id} is not found", request.Id);
                throw new NotFoundException($"Trade Receivable for Customer with id : {request.Id} is not found");
            }
            TRAcc.Name = request.Name;

            // Advance Payments Account
            var AdvancePaymentAcc = await _unitOfWork.Repository<Account>().Query(a => a.Id == customer.AdvancePaymentAccountId).FirstOrDefaultAsync(cancellationToken);
            if (AdvancePaymentAcc is null)
            {
                _logger.LogError("Trade Receivable for Customer with id : {id} is not found", request.Id);
                throw new NotFoundException($"Trade Receivable for Customer with id : {request.Id} is not found");
            }
            AdvancePaymentAcc.Name = request.Name;

            // WIP Account
            var WIPAcc = await _unitOfWork.Repository<Account>().Query(a => a.Id == customer.WIPAccountId).FirstOrDefaultAsync(cancellationToken);
            if (WIPAcc is null)
            {
                _logger.LogError("Trade Receivable for Customer with id : {id} is not found", request.Id);
                throw new NotFoundException($"Trade Receivable for Customer with id : {request.Id} is not found");
            }
            WIPAcc.Name = request.Name;
        }

        // Keep the stored paths so we can restore them if the update fails, and
        // only remove the replaced files once the database change is committed.
        var oldTaxCard = customer.TaxCardDocument;
        var oldCommercialRegister = customer.CommercialRegisterDocument;
        var oldVatCertificate = customer.VatCertificateDocument;
        var oldManufacturingCertificate = customer.ManufacturingCertificateDocument;

        string? newTaxCard = null;
        string? newCommercialRegister = null;
        string? newVatCertificate = null;
        string? newManufacturingCertificate = null;

        try
        {
            if (request.TaxCardDocument is not null)
            {
                newTaxCard = DocumentSetting.UploadFile(request.TaxCardDocument, request.Name);
                customer.TaxCardDocument = newTaxCard;
            }

            if (request.CommercialRegisterDocument is not null)
            {
                newCommercialRegister = DocumentSetting.UploadFile(request.CommercialRegisterDocument, request.Name);
                customer.CommercialRegisterDocument = newCommercialRegister;
            }

            if (request.VatCertificateDocument is not null)
            {
                newVatCertificate = DocumentSetting.UploadFile(request.VatCertificateDocument, request.Name);
                customer.VatCertificateDocument = newVatCertificate;
            }

            if (request.ManufacturingCertificateDocument is not null)
            {
                newManufacturingCertificate = DocumentSetting.UploadFile(request.ManufacturingCertificateDocument, request.Name);
                customer.ManufacturingCertificateDocument = newManufacturingCertificate;
            }

            customer.Address = request.Address;
            customer.ContactPeople.Clear();
            foreach (var contact in request.ContactPeople)
            {
                customer.ContactPeople.Add(new ContactPerson
                {
                    Name = contact.Name,
                    Title = contact.Title,
                    PhoneNumber = contact.PhoneNumber,
                    Email = contact.Email
                });
            }

            _unitOfWork.Repository<Customer>().Update(customer);
            await _unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);

            // The update did not persist: drop any freshly uploaded files and keep
            // the entity pointing at the old ones.
            if (newTaxCard is not null) DocumentSetting.DeleteFile(newTaxCard);
            if (newCommercialRegister is not null) DocumentSetting.DeleteFile(newCommercialRegister);
            if (newVatCertificate is not null) DocumentSetting.DeleteFile(newVatCertificate);
            if (newManufacturingCertificate is not null) DocumentSetting.DeleteFile(newManufacturingCertificate);

            customer.TaxCardDocument = oldTaxCard;
            customer.CommercialRegisterDocument = oldCommercialRegister;
            customer.VatCertificateDocument = oldVatCertificate;
            customer.ManufacturingCertificateDocument = oldManufacturingCertificate;

            throw;
        }

        // The row is saved; the replaced files are no longer referenced.
        if (newTaxCard is not null && !string.IsNullOrWhiteSpace(oldTaxCard))
            DocumentSetting.DeleteFile(oldTaxCard);

        if (newCommercialRegister is not null && !string.IsNullOrWhiteSpace(oldCommercialRegister))
            DocumentSetting.DeleteFile(oldCommercialRegister);

        if (newVatCertificate is not null && !string.IsNullOrWhiteSpace(oldVatCertificate))
            DocumentSetting.DeleteFile(oldVatCertificate);

        if (newManufacturingCertificate is not null && !string.IsNullOrWhiteSpace(oldManufacturingCertificate))
            DocumentSetting.DeleteFile(oldManufacturingCertificate);

        return true;
    }
}
