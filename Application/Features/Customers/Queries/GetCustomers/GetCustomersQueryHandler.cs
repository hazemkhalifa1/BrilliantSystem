using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Customers.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Customers.Queries;

public sealed class GetCustomersQueryHandler : IQueryHandler<GetCustomersQuery, IReadOnlyList<CustomerResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCustomersQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IReadOnlyList<CustomerResponse>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<Customer>().Query();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(c =>
                c.Name.Contains(search)
                || c.Email.Contains(search)
                || c.PhoneNumber.Contains(search));
        }

        var customers = await query
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(CustomerResponse.MapToResponse)
            .ToListAsync();

        return customers;
    }
}
