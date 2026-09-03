using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Dtos;
using BrilliantSystem.Application.Interfaces;

namespace BrilliantSystem.Application.Features.Attendance.Queries.GetAllLogs
{
    public class GetAllLogsQueryHandler : IQueryHandler<GetAllLogsQuery, PagedResult<AttendanceLog>>
    {
        private readonly IZKTecoService _zkBL;

        public GetAllLogsQueryHandler(IZKTecoService zkBL)
        {
            _zkBL = zkBL;
        }

        public async Task<PagedResult<AttendanceLog>> Handle(GetAllLogsQuery request, CancellationToken cancellationToken)
        {
            var all = await _zkBL.GetAttendanceLogsAsync("192.168.1.201", 4370, 2001);

            // Filtering: employee code (partial), date range (inclusive).
            var filtered = all.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(request.EmployeeCode))
            {
                var code = request.EmployeeCode.Trim();
                filtered = filtered.Where(l =>
                    l.EmployeeCode.Contains(code, StringComparison.OrdinalIgnoreCase));
            }

            if (request.FromDate.HasValue)
            {
                var from = request.FromDate.Value.Date;
                filtered = filtered.Where(l => l.DateTime.Date >= from);
            }

            if (request.ToDate.HasValue)
            {
                var to = request.ToDate.Value.Date;
                filtered = filtered.Where(l => l.DateTime.Date <= to);
            }

            var totalCount = filtered.Count();

            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 20 : request.PageSize;

            var items = filtered
                .OrderByDescending(l => l.DateTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<AttendanceLog>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}
