using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Attendance.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Attendance.Queries.GetDailyLogs
{
    public class GetDailyLogsQueryHandler : IQueryHandler<GetDailyLogsQuery, PagedResult<DalyAttendanceLogDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetDailyLogsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<DalyAttendanceLogDto>> Handle(GetDailyLogsQuery request, CancellationToken cancellationToken)
        {

            var query = _unitOfWork.Repository<DailyAttendanceLog>().Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.EmployeeCode))
            {
                var code = request.EmployeeCode.Trim();
                query = query.Where(x => x.EmployeeCode.Contains(code) ||
                                         x.Employee.Name.Contains(code));
            }

            if (request.FromDate.HasValue)
                query = query.Where(x => x.Date >= request.FromDate);

            if (request.ToDate.HasValue)
                query = query.Where(x => x.Date <= request.ToDate);

            var totalCount = await query.CountAsync(cancellationToken);

            var currentPage = request.Page < 1 ? 1 : request.Page;
            var currentPageSize = request.PageSize < 1 ? 20 : request.PageSize;

            var items = await query
                .OrderByDescending(x => x.Date)
                .ThenBy(x => x.EmployeeCode)
                .Skip((currentPage - 1) * currentPageSize)
                .Take(currentPageSize)
                .Select(x => new DalyAttendanceLogDto
                {
                    Id = x.Id,
                    EmployeeCode = x.EmployeeCode,
                    EmployeeName = x.Employee.Name,
                    Date = x.Date,
                    TimeIn = x.TimeIn,
                    TotalLate = x.TotalLate,
                    TimeOut = x.TimeOut,
                    Status = x.Status,
                    Notes = x.Notes
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<DalyAttendanceLogDto>
            {
                Items = items,
                Page = currentPage,
                PageSize = currentPageSize,
                TotalCount = totalCount
            };
        }
    }
}