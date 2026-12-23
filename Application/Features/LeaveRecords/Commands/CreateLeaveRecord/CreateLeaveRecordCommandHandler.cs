using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.CreateLeaveRecord
{
    public class CreateLeaveRecordCommandHandler : IQueryHandler<CreateLeaveRecordCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateLeaveRecordCommandHandler> _logger;

        public CreateLeaveRecordCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateLeaveRecordCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateLeaveRecordCommand request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<Employee>()
                .Query(x => x.Id == request.EmployeeId)
                .Include(x => x.LeaveRecords)
                .FirstOrDefaultAsync(cancellationToken);

            if (employee is null)
            {
                _logger.LogError("Employee {EmployeeId} not found while creating LeaveRecord", request.EmployeeId);
                throw new ConflictException("Employee not found");
            }

            if (await _unitOfWork.Repository<LeaveRecord>().Query()
                .AnyAsync(x => x.EmployeeId == request.EmployeeId
                            && (x.LeaveDate == request.LeaveDate || x.ToDate > request.LeaveDate)
                            && (x.ToDate == request.ToDate || x.ToDate > request.ToDate)
                            && x.Days == request.Days, cancellationToken))
            {
                _logger.LogError("This leave record already exists");
                throw new ConflictException("This leave record already exists");
            }

            var existingRecord = await _unitOfWork.Repository<LeaveRecord>().Query()
                .Where(x => x.EmployeeId == request.EmployeeId
                         && x.Reason == request.Reason
                         && x.ToDate == request.LeaveDate.AddDays(-1))
                .FirstOrDefaultAsync(cancellationToken);

            if (existingRecord is not null)
            {
                existingRecord.Days += request.Days;
                existingRecord.ToDate = request.ToDate;
            }
            else
            {
                await _unitOfWork.Repository<LeaveRecord>()
                    .AddAsync(CreateLeaveRecordCommand.ToEntity(request), cancellationToken);
            }

            await LeaveRecordLogHelper.AddMissingLogsAsync(
                _unitOfWork, employee, request.LeaveDate, request.ToDate, request.Reason, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating LeaveRecord Failed");
                throw new Exception("Failed to create LeaveRecord");
            }

            return true;
        }
    }
}
