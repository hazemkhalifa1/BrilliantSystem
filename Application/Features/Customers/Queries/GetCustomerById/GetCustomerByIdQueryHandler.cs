using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Customers.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Customers.Queries;

public sealed class GetCustomerByIdQueryHandler : IQueryHandler<GetCustomerByIdQuery, CustomerResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetCustomerByIdQueryHandler> _logger;

    public GetCustomerByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetCustomerByIdQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<CustomerResponse> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Repository<Customer>()
                .Query(c => c.Id == request.Id)
                .AsNoTracking()
                .Select(CustomerResponse.MapToResponse)
                .FirstOrDefaultAsync(cancellationToken);

        if (customer is null)
        {
            _logger.LogError("Customer with id : {Id} not found", request.Id);
            throw new NotFoundException($"Customer with id : {request.Id} not found");
        }

        return customer;
    }
}
