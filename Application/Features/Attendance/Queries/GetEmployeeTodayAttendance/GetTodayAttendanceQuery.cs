using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Attendance.Dtos;

namespace BrilliantSystem.Application.Features.Attendance.Queries.GetTodayAttendance
{
    public record GetTodayAttendanceQuery : IQuery<PagedResult<DalyAttendanceLogDto>>
    {
        public DateOnly Date { get; set; }
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 20;
    }
}
