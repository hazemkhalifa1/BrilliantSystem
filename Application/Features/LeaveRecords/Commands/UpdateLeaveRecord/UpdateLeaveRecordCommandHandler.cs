using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.UpdateLeaveRecord
{
    public class UpdateLeaveRecordCommandHandler : IQueryHandler<UpdateLeaveRecordCommand, LeaveRecordDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateLeaveRecordCommandHandler> _logger;

        public UpdateLeaveRecordCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateLeaveRecordCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<LeaveRecordDto> Handle(UpdateLeaveRecordCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<LeaveRecord>()
                .Query(lr => lr.Id == request.Id)
                .FirstOrDefaultAsync();

            if (oldEntity is null)
            {
                _logger.LogError("LeaveRecord With Id {Id} Not Found", request.Id);
                throw new NotFoundException("LeaveRecord is not found");
            }

            UpdateLeaveRecordCommand.ToEntity(request, ref oldEntity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to Update LeaveRecord");
                throw new Exception("Failed to Update LeaveRecord");
            }

            return LeaveRecordDto.ToDto.Compile()(oldEntity);
        }
    }
}
