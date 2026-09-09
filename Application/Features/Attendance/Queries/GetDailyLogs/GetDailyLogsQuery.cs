using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Attendance.Dtos;

namespace BrilliantSystem.Application.Features.Attendance.Queries.GetDailyLogs
{
    public record GetDailyLogsQuery : IQuery<PagedResult<DalyAttendanceLogDto>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? EmployeeCode { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
    }
}