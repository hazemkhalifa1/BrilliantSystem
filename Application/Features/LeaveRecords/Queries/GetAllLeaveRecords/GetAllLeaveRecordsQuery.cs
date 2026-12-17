using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.LeaveRecords.Queries.GetAllLeaveRecords
{
    public record GetAllLeaveRecordsQuery : IQuery<PagedResult<LeaveRecordDto>>
    {
        public string? Search { get; set; }
        public DateOnly? DateSearch { get; set; }
        public Guid? EmployeeId { get; set; }
        public EmployeeType? EmployeeType { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
