using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BOQRequests.Dtos;
using BrilliantSystem.Application.Features.SalesDatas.Dtos;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.BOQRequests.Queries.GetRequestById
{
    public class GetRequestByIdQueryHandler : IQueryHandler<GetRequestByIdQuery, BOQRequestDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestService _requestService;

        public GetRequestByIdQueryHandler(IUnitOfWork unitOfWork, IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _requestService = requestService;
        }

        public async Task<BOQRequestDto> Handle(GetRequestByIdQuery request, CancellationToken cancellationToken)
        {
            var requestDto = await _requestService.GetRequestByIdAsync(request.RequestId, cancellationToken);
            if (requestDto is null)
                throw new KeyNotFoundException($"There is no requests with id {request.RequestId}");

            var salesDataDto = await _unitOfWork.Repository<SalesData>().Query(s => s.RequestId == requestDto.Id).Select(SalesDataDto.ToDto).FirstOrDefaultAsync(cancellationToken);
            if (salesDataDto is null)
                throw new KeyNotFoundException($"There is no Sales Data with Request id {request.RequestId}");

            var dto = new BOQRequestDto
            {
                Request = requestDto,
                SalesData = salesDataDto
            };

            return dto;
        }
    }
}
