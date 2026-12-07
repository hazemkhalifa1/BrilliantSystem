using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Customers.Commands;

public sealed class DeleteCustomerCommandHandler : ICommandHandler<DeleteCustomerCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteCustomerCommandHandler> _logger;

    public DeleteCustomerCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteCustomerCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(request.Id, cancellationToken);

        if (customer == null)
        {
            _logger.LogWarning("Customer with ID {CustomerId} not found.", request.Id);
            throw new NotFoundException(nameof(Customer), request.Id);
        }

        // Trade Receivables Account
        var TRAcc = await _unitOfWork.Repository<Account>().Query(a => a.Id == customer.TRAccountId).FirstOrDefaultAsync(cancellationToken);
        if (TRAcc is null)
        {
            _logger.LogError("Trade Receivable for Customer with id : {id} is not found", request.Id);
            throw new NotFoundException($"Trade Receivable for Customer with id : {request.Id} is not found");
        }

        // Advance Payments Account
        var AdvancePaymentAcc = await _unitOfWork.Repository<Account>().Query(a => a.Id == customer.AdvancePaymentAccountId).FirstOrDefaultAsync(cancellationToken);
        if (AdvancePaymentAcc is null)
        {
            _logger.LogError("Trade Receivable for Customer with id : {id} is not found", request.Id);
            throw new NotFoundException($"Trade Receivable for Customer with id : {request.Id} is not found");
        }

        // WIP Account
        var WIPAcc = await _unitOfWork.Repository<Account>().Query(a => a.Id == customer.WIPAccountId).FirstOrDefaultAsync(cancellationToken);
        if (WIPAcc is null)
        {
            _logger.LogError("Trade Receivable for Customer with id : {id} is not found", request.Id);
            throw new NotFoundException($"Trade Receivable for Customer with id : {request.Id} is not found");
        }
        await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
        try
        {
            _unitOfWork.Repository<Customer>().Delete(customer);
            _unitOfWork.Repository<Account>().Delete(TRAcc);
            _unitOfWork.Repository<Account>().Delete(WIPAcc);
            _unitOfWork.Repository<Account>().Delete(AdvancePaymentAcc);
            await trans.CommitAsync();

            if (customer.TaxCardDocument is not null)
                DocumentSetting.DeleteFile(customer.TaxCardDocument);

            if (customer.CommercialRegisterDocument is not null)
                DocumentSetting.DeleteFile(customer.CommercialRegisterDocument);

            if (customer.VatCertificateDocument is not null)
                DocumentSetting.DeleteFile(customer.VatCertificateDocument);

            if (customer.ManufacturingCertificateDocument is not null)
                DocumentSetting.DeleteFile(customer.ManufacturingCertificateDocument);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to delete {ex}");
            await trans.RollbackAsync(cancellationToken);
            throw;
        }
        await _unitOfWork.CompleteAsync(cancellationToken);

        return true;
    }
}
