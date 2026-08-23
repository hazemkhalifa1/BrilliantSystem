using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Customers.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Customers.Commands;

public sealed class UpdateCustomerCommandHandler : ICommandHandler<UpdateCustomerCommand, CustomerResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateCustomerCommandHandler> _logger;

    public UpdateCustomerCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateCustomerCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<CustomerResponse> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Repository<Customer>()
                .Query(c => c.Id == request.Id)
                .SingleOrDefaultAsync(cancellationToken);
        if (customer is null)
        {
            _logger.LogError("Customer with id : {id} is not found", request.Id);
            throw new NotFoundException($"Customer with id : {request.Id} is not found");
        }

        if (await _unitOfWork.Repository<Customer>().ExistsAsync(
                c => c.Email == request.Email && c.Id != request.Id, cancellationToken))
        {
            _logger.LogWarning("Attempted to update a customer with a duplicate email.");
            throw new ConflictException($"A customer with email '{request.Email}' already exists.");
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

        customer.Email = request.Email;
        customer.PhoneNumber = request.PhoneNumber;
        customer.Address = request.Address;

        _unitOfWork.Repository<Customer>().Update(customer);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return CustomerResponse.MapToResponse.Compile()(customer);
    }
}
