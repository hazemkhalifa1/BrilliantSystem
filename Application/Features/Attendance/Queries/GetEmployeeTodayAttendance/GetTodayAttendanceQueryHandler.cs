using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Attendance.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Attendance.Queries.GetTodayAttendance
{
    public class GetTodayAttendanceQueryHandler : IQueryHandler<GetTodayAttendanceQuery, PagedResult<DalyAttendanceLogDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetTodayAttendanceQueryHandler> _logger;

        public GetTodayAttendanceQueryHandler(IUnitOfWork unitOfWork, ILogger<GetTodayAttendanceQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<DalyAttendanceLogDto>> Handle(GetTodayAttendanceQuery request, CancellationToken cancellationToken)
        {
            var attendanceLogs = await _unitOfWork.Repository<DailyAttendanceLog>()
                .Query(l => l.Date == request.Date)
                .Select(l => new DalyAttendanceLogDto
                {
                    Id = l.Id,
                    EmployeeId = l.EmployeeId,
                    EmployeeCode = l.EmployeeCode,
                    EmployeeName = l.Employee.Name,
                    Date = l.Date,
                    TimeIn = l.TimeIn,
                    TotalLate = l.TotalLate,
                    TimeOut = l.TimeOut,
                    Status = l.Status,
                    Notes = l.Notes
                })
                .ToListAsync(cancellationToken);

            var loggedCodes = attendanceLogs.Select(d => d.EmployeeCode).ToList();
            var missingEmployees = await _unitOfWork.Repository<Employee>()
                .Query(e => e.Status != EmployeeStatus.Terminated && !loggedCodes.Contains(e.EmployeeCode))
                .Select(e => new DalyAttendanceLogDto
                {
                    EmployeeId = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    EmployeeName = e.Name,
                    Date = DateOnly.FromDateTime(DateTime.Today),
                    TimeIn = null,
                    TimeOut = null,
                    //TotalLate = TimeSpan.Zero,
                    Status = AttendanceDailyStatus.Absent
                })
                .ToListAsync(cancellationToken);

            var all = attendanceLogs
                .Concat(missingEmployees)
                .OrderBy(d => d.EmployeeName)
                .ToList();

            var totalCount = all.Count;
            var pagedItems = all
                .OrderByDescending(l => l.TimeIn)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PagedResult<DalyAttendanceLogDto>
            {
                Items = pagedItems,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
