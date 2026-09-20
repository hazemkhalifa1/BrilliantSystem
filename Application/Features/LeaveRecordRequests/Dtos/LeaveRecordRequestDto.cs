using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.LeaveRecordRequests.Dtos
{
    public record LeaveRecordRequestDto
    {
        public RequestDto RequestDto { get; set; } = null!;
        public LeaveRecordDto LeaveRecordDto { get; set; } = null!;

        public static Expression<Func<LeaveRecord, LeaveRecordRequestDto>> FromEntity =>
            l => new LeaveRecordRequestDto
            {
                LeaveRecordDto = LeaveRecordDto.FromEntity(l),
                RequestDto = RequestDto.FromEntiy(l.Request)
            };
    }
}
