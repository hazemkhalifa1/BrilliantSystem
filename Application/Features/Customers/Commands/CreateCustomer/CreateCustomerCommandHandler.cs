using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Customers.Responses;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Customers.Commands;

public sealed class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand, CustomerResponse>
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

    public async Task<CustomerResponse> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        if (await _unitOfWork.Repository<Customer>().ExistsAsync(
                c => c.Email == request.Email, cancellationToken))
        {
            _logger.LogWarning("Attempted to create a customer with a duplicate email.");
            throw new ConflictException($"A customer with email '{request.Email}' already exists.");
        }

        var customer = new Customer
        {
            Name = request.Name,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
        };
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
            await trans.RollbackAsync(cancellationToken);
            throw;

        }
        return CustomerResponse.MapToResponse.Compile()(customer);
    }
}
