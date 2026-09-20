using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.LeaveRecordRequests.Dtos;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.LeaveRecordRequests.Queries
{
    public class GetLeaveRequestQueryHandler : IQueryHandler<GetLeaveRequestQuery, LeaveRecordRequestDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetLeaveRequestQueryHandler> _logger;
        private readonly IRequestService _requestService;
        public GetLeaveRequestQueryHandler(IUnitOfWork unitOfWork, ILogger<GetLeaveRequestQueryHandler> logger, IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
        }

        public async Task<LeaveRecordRequestDto> Handle(GetLeaveRequestQuery request, CancellationToken cancellationToken)
        {
            var requestDto = await _requestService.GetRequestByIdAsync(request.RequestId, cancellationToken);
            if (requestDto is null)
            {
                _logger.LogError("Can not found Request with id {RequestId}", request.RequestId);
                throw new NotFoundException($"Can not found Request with id {request.RequestId}");
            }

            var leaveRequestDto = await _unitOfWork.Repository<LeaveRecord>().Query(l => l.RequestId == request.RequestId).Select(LeaveRecordDto.ToDto).FirstOrDefaultAsync(cancellationToken);

            if (leaveRequestDto is null)
            {
                _logger.LogError("Can not found Leave Request with id {RequestId}", request.RequestId);
                throw new NotFoundException($"Can not found Leave Request with id {request.RequestId}");
            }

            return new LeaveRecordRequestDto
            {
                LeaveRecordDto = leaveRequestDto,
                RequestDto = requestDto
            };
        }
    }
}
