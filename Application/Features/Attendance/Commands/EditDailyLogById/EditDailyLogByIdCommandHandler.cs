using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Attendance.Commands.EditDailyLogById
{
    public class EditDailyLogByIdCommandHandler : ICommandHandler<EditDailyLogByIdCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EditDailyLogByIdCommandHandler> _logger;

        public EditDailyLogByIdCommandHandler(IUnitOfWork unitOfWork, ILogger<EditDailyLogByIdCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(EditDailyLogByIdCommand request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<Employee>().SingleOrDefaultAsync(x => x.Id == request.EmployeeId, cancellationToken);

            if (employee is null)
                throw new NotFoundException("Employee", request.EmployeeId);

            var repository = _unitOfWork.Repository<DailyAttendanceLog>();

            DailyAttendanceLog? log = null;

            if (request.Id != Guid.Empty)
                log = await repository.GetByIdAsync(request.Id, cancellationToken);

            // Absent employees are synthesised by GetTodayAttendance and have no
            // stored row yet, so fall back to matching on EmployeeCode + Date.
            if (log is null && request.EmployeeCode != 0 && request.Date.HasValue)
            {

                var date = request.Date.Value;
                log = await repository.SingleOrDefaultAsync(x => x.EmployeeCode == request.EmployeeCode && x.Date == date, cancellationToken);
            }

            if (log is null)
            {
                if (request.EmployeeCode == 0 || !request.Date.HasValue)
                {
                    _logger.LogWarning("DailyAttendanceLog with Id {Id} not found.", request.Id);
                    throw new KeyNotFoundException($"DailyAttendanceLog with Id {request.Id} not found.");
                }

                log = new DailyAttendanceLog
                {
                    EmployeeCode = request.EmployeeCode,
                    EmployeeId = request.EmployeeId,
                    TimeIn = request.TimeIn.HasValue ? request.TimeIn.Value : null,
                    TimeOut = request.TimeOut.HasValue ? request.TimeOut.Value : null,
                    Date = request.Date.Value,
                    Status = request.Status,
                    Notes = request.Notes,
                    TotalOvertime = request.TotalOverTime,
                    TotalLate = request.TotalLate,
                    CreatedAt = DateTime.Now
                };
                await repository.AddAsync(log, cancellationToken);
            }
            else
            {
                log.Status = request.Status;
                log.Notes = request.Notes;
                log.TimeIn = request.TimeIn.HasValue ? request.TimeIn.Value : null;
                log.TimeOut = request.TimeOut.HasValue ? request.TimeOut.Value : null;
                log.TotalOvertime = request.TotalOverTime;
                log.TotalLate = request.TotalLate;
                repository.Update(log);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }
}
