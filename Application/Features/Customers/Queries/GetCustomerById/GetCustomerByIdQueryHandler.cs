using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Customers.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Customers.Queries;

public sealed class GetCustomerByIdQueryHandler : IQueryHandler<GetCustomerByIdQuery, CustomerDetailsDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetCustomerByIdQueryHandler> _logger;

    public GetCustomerByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetCustomerByIdQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<CustomerDetailsDto> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Repository<Customer>()
                .Query(c => c.Id == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

        if (customer is null)
        {
            _logger.LogError("Customer with id : {Id} not found", request.Id);
            throw new NotFoundException($"Customer with id : {request.Id} not found");
        }

        var cashTransactions = await _unitOfWork.Repository<CashTransaction>()
                .Query(ct => ct.AccountId == customer.AdvancePaymentAccountId || ct.AccountId == customer.TRAccountId || ct.AccountId == customer.WIPAccountId)
                .AsNoTracking()
                .Select(CashTransactionDto.ToDto)
                .ToListAsync(cancellationToken);
        var customerDetailsDto = new CustomerDetailsDto
        {
            Customer = new CustomerResponse
            {
                Id = customer.Id.ToString(),
                Name = customer.Name,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.Address,
            },
            CustomerCashTransaction = cashTransactions
        };

        return customerDetailsDto;
    }
}
