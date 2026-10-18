using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.UpdateLeaveRecord
{
    public record UpdateLeaveRecordCommand : IQuery<LeaveRecordDto>
    {
        public Guid Id { get; set; }
        public DateOnly LeaveDate { get; set; }
        public DateOnly ToDate { get; set; }
        public LeaveReason Reason { get; set; }
        public decimal Days { get; set; }
        public string Notes { get; set; } = string.Empty;
        public Guid EmployeeId { get; set; }

        public static LeaveRecord ToEntity(UpdateLeaveRecordCommand command, ref LeaveRecord entity)
        {
            entity.LeaveDate = command.LeaveDate;
            entity.ToDate = command.ToDate;
            entity.Reason = command.Reason;
            entity.Days = command.Days;
            entity.Notes = command.Notes;
            entity.EmployeeId = command.EmployeeId;
            return entity;
        }
    }
}
