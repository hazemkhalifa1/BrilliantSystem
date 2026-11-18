using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.LeaveRecords;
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
                .FirstOrDefaultAsync(cancellationToken);

            if (leaveRecord is null)
            {
                _logger.LogError("LeaveRecord With Id {Id} Not Found", request.Id);
                throw new NotFoundException("LeaveRecord is not found");
            }

            var logRepository = _unitOfWork.Repository<DailyAttendanceLog>();

            // Remove the leave-generated logs (Vacation / ReplacementDayOff) inside the record
            // range so the days don't stay marked as vacation after the record is gone.
            // Logs that came from fingerprints (synced status) are never touched, so a real
            // punch on a leave day survives the deletion.
            var leaveLogs = (await logRepository
                .GetAsync(l => l.EmployeeId == leaveRecord.EmployeeId
                           && l.Date >= leaveRecord.LeaveDate
                           && l.Date <= leaveRecord.ToDate, cancellationToken))
                .Where(LeaveRecordLogHelper.IsLeaveLog)
                .ToList();

            foreach (var log in leaveLogs)
                logRepository.Delete(log);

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
