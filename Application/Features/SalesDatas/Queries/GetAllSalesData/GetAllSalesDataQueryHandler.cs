using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SalesDatas.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.SalesDatas.Queries.GetAllSalesData
{
    public class GetAllSalesDataQueryHandler : IQueryHandler<GetAllSalesDataQuery, PagedResult<SalesDataDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllSalesDataQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<SalesDataDto>> Handle(GetAllSalesDataQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<SalesData>().Query();

            if (!String.IsNullOrEmpty(request.Search))
                query = query.Where(s =>
                s.ContactPeople.Any(cp => cp.Name.Contains(request.Search) ||
                    cp.PhoneNumber.Contains(request.Search) ||
                    cp.Email.Contains(request.Search)) ||
                s.Location.Contains(request.Search) ||
                s.FactoryName.Contains(request.Search) ||
                s.FactoryStatus.Contains(request.Search) ||
                s.FactoryType.Contains(request.Search) ||
                s.Question.Contains(request.Search) ||
                s.CreatedBy.FullName.Contains(request.Search));

            var count = await query.CountAsync(cancellationToken);

            var items = await query.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).Select(SalesDataDto.ToDto).ToListAsync(cancellationToken);

            return new PagedResult<SalesDataDto> { Items = items, Page = request.Page, PageSize = request.PageSize, TotalCount = count };
        }
    }
}
