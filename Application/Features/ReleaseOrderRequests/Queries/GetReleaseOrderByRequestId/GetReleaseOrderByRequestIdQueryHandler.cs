using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Dtos;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Queries.GetReleaseOrderById;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Queries.GetReleaseOrderByRequestId
{
    public record GetReleaseOrderByRequestIdQuery(Guid RequestId) : IQuery<ReleaseOrderDto>;

    public class GetReleaseOrderByRequestIdQueryHandler : IQueryHandler<GetReleaseOrderByRequestIdQuery, ReleaseOrderDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetReleaseOrderByIdQueryHandler> _logger;

        public GetReleaseOrderByRequestIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetReleaseOrderByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ReleaseOrderDto> Handle(GetReleaseOrderByRequestIdQuery request, CancellationToken cancellationToken)
        {
            var releaseOrder = await _unitOfWork.Repository<ReleaseOrder>()
                .Query(ro => ro.RequestId == request.RequestId)
                .Select(ReleaseOrderDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (releaseOrder == null)
            {
                _logger.LogWarning("ReleaseOrder with Id {ReleaseOrderId} not found.", request.RequestId);
                throw new KeyNotFoundException($"ReleaseOrder with Id {request.RequestId} not found.");
            }

            return releaseOrder;
        }
    }
}
