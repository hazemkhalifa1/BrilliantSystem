using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeById
{
    public class GetEmployeeByIdQueryHandler : IQueryHandler<GetEmployeeByIdQuery, EmployeeProfileDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetEmployeeByIdQueryHandler> _logger;

        public GetEmployeeByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetEmployeeByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<EmployeeProfileDto> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<Employee>()
                .Query(e => e.Id == request.Id)
                .AsNoTracking()
                .Include(e => e.LeaveRecords)
                .Select(EmployeeProfileDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (employee == null)
            {
                _logger.LogWarning("Employee with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("Employee Not Found");
            }

            var shift = await _unitOfWork.Repository<Shift>()
                .GetByIdAsync(employee.ShiftId);

            // Guard against names imported with embedded line breaks.
            employee.NormalizeText();

            var year = DateTime.Now.Year;
            var usedLeaveDays = await _unitOfWork.Repository<LeaveRecord>()
                .Query(lr => lr.EmployeeId == request.Id
                    && lr.LeaveDate.Year == year
                    && (lr.Reason == LeaveReason.A || lr.Reason == LeaveReason.C || lr.Reason == LeaveReason.S))
                .SumAsync(lr => (decimal?)lr.Days, cancellationToken) ?? 0m;
            employee.RemainingBalance = employee.AnnualBalance - usedLeaveDays;

            if (shift == null)
            {
                _logger.LogWarning("Shift for Employee with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("Shift Not Found");
            }

            var DalyAttendance = await _unitOfWork.Repository<DailyAttendanceLog>()
                            .GetAsync(d =>
                                d.EmployeeId == request.Id &&
                                d.Date >= request.from &&
                                (!request.to.HasValue || d.Date <= request.to.Value));

            employee.TotalAttendance = DalyAttendance.Count();

            employee.TotalLate = DalyAttendance
                .Where(d => d.TotalLate != TimeSpan.Zero).Aggregate(TimeSpan.Zero, (acc, t) => acc + t.TotalLate);

            employee.TotalOvertime = DalyAttendance
                .Where(d => d.TotalOvertime != TimeSpan.Zero).Aggregate(TimeSpan.Zero, (acc, t) => acc + t.TotalOvertime);

            return employee;
        }
    }
}