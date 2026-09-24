using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeById
{
    public class GetEmployeeByIdQueryHandler : IQueryHandler<GetEmployeeByIdQuery, EmployeeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetEmployeeByIdQueryHandler> _logger;

        public GetEmployeeByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetEmployeeByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<EmployeeDto> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<Employee>()
                .Query(e => e.Id == request.Id)
                .AsNoTracking()
                .Select(EmployeeDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (employee == null)
            {
                _logger.LogWarning("Employee with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("Employee Not Found");
            }

            var shift = await _unitOfWork.Repository<Shift>()
                .GetByIdAsync(employee.ShiftId);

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
                .Where(d => d.TimeIn.HasValue)
                .Select(d =>
                {
                    var timeIn = TimeOnly.FromDateTime(d.TimeIn.Value);
                    var graceEnd = shift.Start.AddMinutes(shift.LateGracePeriod);
                    return timeIn > graceEnd
                        ? (timeIn - graceEnd)
                        : TimeSpan.Zero;
                })
                .Aggregate(TimeSpan.Zero, (acc, t) => acc + t);

            employee.TotalLate = DalyAttendance
                .Where(d => d.TotalLate != TimeSpan.Zero).Aggregate(TimeSpan.Zero, (acc, t) => acc + t.TotalLate);

            employee.TotalOvertime = DalyAttendance
                .Where(d => d.TimeOut.HasValue)
                .Select(d =>
                {
                    var timeOut = TimeOnly.FromDateTime(d.TimeOut.Value);
                    return timeOut > shift.End
                        ? (timeOut - shift.End)
                        : TimeSpan.Zero;
                })
                .Aggregate(TimeSpan.Zero, (acc, t) => acc + t);

            return employee;
        }
    }
}