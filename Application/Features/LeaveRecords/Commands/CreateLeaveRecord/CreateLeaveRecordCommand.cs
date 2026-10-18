using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.CreateLeaveRecord
{
    public record CreateLeaveRecordCommand : IQuery<LeaveRecordDto>
    {
        public DateOnly LeaveDate { get; set; }
        public DateOnly ToDate { get; set; }
        public LeaveReason Reason { get; set; }
        public decimal Days { get; set; }
        public string Notes { get; set; } = string.Empty;
        public Guid EmployeeId { get; set; }

        public static LeaveRecord ToEntity(CreateLeaveRecordCommand command)
        {
            return new LeaveRecord
            {
                LeaveDate = command.LeaveDate,
                ToDate = command.ToDate,
                Reason = command.Reason,
                Days = command.Days,
                Notes = command.Notes,
                EmployeeId = command.EmployeeId
            };
        }
    }
}
