using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Customers.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Customers.Queries;

public sealed class GetCustomersQueryHandler : IQueryHandler<GetCustomersQuery, PagedResult<CustomerResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCustomersQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<PagedResult<CustomerResponse>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<Customer>().Query();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(c =>
                c.Name.Contains(search)
                || c.Address.Contains(search)
                || c.ContactPeople.Any(p =>
                    (p.Name != null && p.Name.Contains(search))
                    || (p.PhoneNumber != null && p.PhoneNumber.Contains(search))
                    || (p.Email != null && p.Email.Contains(search))));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var customers = await query
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(CustomerResponse.MapToResponse)
            .ToListAsync(cancellationToken);

        return new PagedResult<CustomerResponse>
        {
            Items = customers,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}
