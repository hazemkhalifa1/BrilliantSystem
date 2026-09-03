using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Dtos;

namespace BrilliantSystem.Application.Features.Attendance.Queries.GetAllLogs
{
    public record GetAllLogsQuery : IQuery<List<AttendanceLog>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
