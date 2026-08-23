using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.DeleteLeaveRecord
{
    public class DeleteLeaveRecordCommandHandler : IQueryHandler<DeleteLeaveRecordCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteLeaveRecordCommandHandler> _logger;

        public DeleteLeaveRecordCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteLeaveRecordCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteLeaveRecordCommand request, CancellationToken cancellationToken)
        {
            var leaveRecord = await _unitOfWork.Repository<LeaveRecord>()
                .Query(lr => lr.Id == request.Id)
                .FirstAsync(cancellationToken);

            if (leaveRecord is null)
            {
                _logger.LogError("LeaveRecord With Id {Id} Not Found", request.Id);
                throw new NotFoundException("LeaveRecord is not found");
            }

            _unitOfWork.Repository<LeaveRecord>().Delete(leaveRecord);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to delete LeaveRecord");
                throw new Exception("Failed to delete LeaveRecord");
            }

            return true;
        }
    }
}
