using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.UpdateLeaveRecord
{
    public class UpdateLeaveRecordCommandHandler : IQueryHandler<UpdateLeaveRecordCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateLeaveRecordCommandHandler> _logger;

        public UpdateLeaveRecordCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateLeaveRecordCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateLeaveRecordCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<LeaveRecord>()
                .Query(lr => lr.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (oldEntity is null)
            {
                _logger.LogError("LeaveRecord With Id {Id} Not Found", request.Id);
                throw new NotFoundException("LeaveRecord is not found");
            }

            var employee = await _unitOfWork.Repository<Employee>()
                .Query().FirstOrDefaultAsync(x => x.Id == request.EmployeeId, cancellationToken);

            if (employee is null)
            {
                _logger.LogError("Employee {EmployeeId} not found while updating LeaveRecord {Id}", request.EmployeeId, request.Id);
                throw new NotFoundException("Employee is not found");
            }

            var logRepository = _unitOfWork.Repository<DailyAttendanceLog>();

            // Leave-generated logs (Vacation / ReplacementDayOff) inside the CURRENT range of
            // the record. Logs that came from fingerprints (synced status) are never touched.
            var oldLeaveLogs = (await logRepository
                .GetAsync(l => l.EmployeeId == oldEntity.EmployeeId
                           && l.Date >= oldEntity.LeaveDate
                           && l.Date <= oldEntity.ToDate, cancellationToken))
                .Where(LeaveRecordLogHelper.IsLeaveLog)
                .ToList();

            var newDates = new HashSet<DateOnly>();
            for (var date = request.LeaveDate; date <= request.ToDate; date = date.AddDays(1))
                newDates.Add(date);

            if (oldEntity.EmployeeId != request.EmployeeId)
            {
                // The record moved to another employee: the old employee loses its leave logs.
                foreach (var log in oldLeaveLogs)
                    logRepository.Delete(log);
            }
            else
            {
                var expectedStatus = LeaveRecordLogHelper.StatusFor(request.Reason);

                foreach (var log in oldLeaveLogs)
                {
                    if (!newDates.Contains(log.Date))
                    {
                        // The day is no longer part of the leave.
                        logRepository.Delete(log);
                    }
                    else if (log.Status != expectedStatus)
                    {
                        // Reason type changed (Vacation <-> ReplacementDayOff).
                        log.Status = expectedStatus;
                        logRepository.Update(log);
                    }
                }
            }

            // Make sure every day of the NEW range has a log (missing ones are added).
            await LeaveRecordLogHelper.AddMissingLogsAsync(
                _unitOfWork, employee, request.LeaveDate, request.ToDate, request.Reason, cancellationToken);

            UpdateLeaveRecordCommand.ToEntity(request, ref oldEntity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            // result == 0 means nothing actually changed (e.g. saving the same values again);
            // SaveChangesAsync throws on its own when a real failure happens.
            if (result < 0)
            {
                _logger.LogError("Failed to Update LeaveRecord");
                throw new Exception("Failed to Update LeaveRecord");
            }

            return true;
        }
    }
}
