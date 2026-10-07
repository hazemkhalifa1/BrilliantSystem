using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Customers.Queries.GetCustomerNames
{
    public class GetCustomerNamesQueryHandler : IQueryHandler<GetCustomerNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetCustomerNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ItemNameDto>> Handle(GetCustomerNamesQuery request, CancellationToken cancellationToken)
        {
            var ListCustomerNames = await _unitOfWork.Repository<Customer>().Query().Select(c => new ItemNameDto
            {
                Id = c.Id,
                Name = c.Name
            }).ToListAsync(cancellationToken);
            return ListCustomerNames;
        }
    }
}
