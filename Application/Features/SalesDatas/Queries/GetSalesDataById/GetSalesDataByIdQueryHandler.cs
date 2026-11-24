using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.SalesDatas.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.SalesDatas.Queries.GetSalesDataById
{
    public record GetSalesDataByIdQuery(Guid Id) : IQuery<SalesDataDto>;

    public class GetSalesDataByIdQueryHandler : IQueryHandler<GetSalesDataByIdQuery, SalesDataDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetSalesDataByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SalesDataDto> Handle(GetSalesDataByIdQuery request, CancellationToken cancellationToken)
        {
            var salesData = await _unitOfWork.Repository<SalesData>().Query(s => s.Id == request.Id).Select(SalesDataDto.ToDto).FirstOrDefaultAsync(cancellationToken);
            if (salesData == null)
                throw new NotFoundException($"SalesData with Id {request.Id} not found.");

            return salesData;
        }
    }
}
