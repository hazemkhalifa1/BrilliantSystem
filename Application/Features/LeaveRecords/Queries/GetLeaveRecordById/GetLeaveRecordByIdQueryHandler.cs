using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.LeaveRecords.Queries.GetLeaveRecordById
{
    public class GetLeaveRecordByIdQueryHandler : IQueryHandler<GetLeaveRecordByIdQuery, LeaveRecordDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetLeaveRecordByIdQueryHandler> _logger;

        public GetLeaveRecordByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetLeaveRecordByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<LeaveRecordDto> Handle(GetLeaveRecordByIdQuery request, CancellationToken cancellationToken)
        {
            var leaveRecord = await _unitOfWork.Repository<LeaveRecord>()
                .Query(lr => lr.Id == request.Id)
                .AsNoTracking()
                .Select(LeaveRecordDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (leaveRecord == null)
            {
                _logger.LogWarning("LeaveRecord with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("LeaveRecord Not Found");
            }

            return leaveRecord;
        }
    }
}
