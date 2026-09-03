using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Dtos;

namespace BrilliantSystem.Application.Features.Attendance.Queries.GetAllLogs
{
    public record GetAllLogsQuery : IQuery<PagedResult<AttendanceLog>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        public string? EmployeeCode { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}
