using BrilliantSystem.Application.Common;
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
            var repository = _unitOfWork.Repository<DailyAttendanceLog>();

            DailyAttendanceLog? log = null;

            if (request.Id != Guid.Empty)
                log = await repository.GetByIdAsync(request.Id, cancellationToken);

            // Absent employees are synthesised by GetTodayAttendance and have no
            // stored row yet, so fall back to matching on EmployeeCode + Date.
            if (log is null && !string.IsNullOrWhiteSpace(request.EmployeeCode) && request.Date.HasValue)
            {
                var code = request.EmployeeCode.Trim();
                var date = request.Date.Value;
                log = await repository.SingleOrDefaultAsync(x => x.EmployeeCode == code && x.Date == date, cancellationToken);
            }

            if (log is null)
            {
                if (string.IsNullOrWhiteSpace(request.EmployeeCode) || !request.Date.HasValue)
                {
                    _logger.LogWarning("DailyAttendanceLog with Id {Id} not found.", request.Id);
                    throw new KeyNotFoundException($"DailyAttendanceLog with Id {request.Id} not found.");
                }

                log = new DailyAttendanceLog
                {
                    EmployeeCode = request.EmployeeCode.Trim(),
                    EmployeeId = request.EmployeeId,
                    Date = request.Date.Value,
                    Status = request.Status,
                    Notes = request.Notes,
                    TotalLate = TimeSpan.Zero,
                    CreatedAt = DateTime.Now
                };
                await repository.AddAsync(log, cancellationToken);
            }
            else
            {
                log.Status = request.Status;
                log.Notes = request.Notes;
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }
}
