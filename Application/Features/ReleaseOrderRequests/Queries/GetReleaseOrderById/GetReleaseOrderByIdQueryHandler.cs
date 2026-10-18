using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Queries.GetReleaseOrderById
{
    public class GetReleaseOrderByIdQueryHandler : IQueryHandler<GetReleaseOrderByIdQuery, ReleaseOrderDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetReleaseOrderByIdQueryHandler> _logger;

        public GetReleaseOrderByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetReleaseOrderByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ReleaseOrderDto> Handle(GetReleaseOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var releaseOrder = await _unitOfWork.Repository<ReleaseOrder>()
                .Query(ro => ro.RequestId == request.ReleaseOrderId)
                .Select(ReleaseOrderDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (releaseOrder == null)
            {
                _logger.LogWarning("ReleaseOrder with Id {ReleaseOrderId} not found.", request.ReleaseOrderId);
                throw new KeyNotFoundException($"ReleaseOrder with Id {request.ReleaseOrderId} not found.");
            }

            return releaseOrder;
        }
    }
}