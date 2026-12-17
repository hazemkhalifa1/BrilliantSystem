using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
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
            var late = TimeSpan.Zero;
            var overTime = TimeSpan.Zero;
            if (employee.EmployeeType == EmployeeType.Projects)
            {
                var shift = await _unitOfWork.Repository<Shift>().SingleOrDefaultAsync(x => x.Id == employee.ShiftId, cancellationToken);
                if (shift is null)
                    throw new NotFoundException("Shift", employee.ShiftId);

                var exitperm = await _unitOfWork.Repository<ExitPermit>().SingleOrDefaultAsync(x => x.ExitPermitDate == request.Date && x.EmployeeId == employee.Id);
                if (exitperm is not null)
                {
                    if (exitperm.Type == ExitPermitType.In)
                        shift.Start = shift.Start.AddHours(exitperm.Houers);
                    else if (exitperm.Type == ExitPermitType.Out)
                        shift.End = shift.End.AddHours(-exitperm.Houers);
                }
                var leave = await _unitOfWork.Repository<LeaveRecord>().SingleOrDefaultAsync(x => x.LeaveDate == request.Date && x.EmployeeId == employee.Id && x.Days < 1);
                if (leave is not null)
                {
                    var HalfHours = ((shift.End - shift.Start) / 2).TotalHours;
                    if (string.Equals(leave.Notes, "in", StringComparison.OrdinalIgnoreCase))
                        shift.Start = shift.Start.AddHours(HalfHours);
                    else if (string.Equals(leave.Notes, "out", StringComparison.OrdinalIgnoreCase))
                        shift.End = shift.End.AddHours(-HalfHours);
                }
                late = TimeOnly.FromDateTime(request.TimeIn.Value) - shift.Start;
                overTime = TimeOnly.FromDateTime(request.TimeOut.Value) - shift.End;
            }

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
                    TotalOvertime = overTime,
                    TotalLate = late,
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
                log.TotalOvertime = overTime;
                log.TotalLate = late;
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }
}
