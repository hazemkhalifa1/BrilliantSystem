using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.LeaveRecords.Dtos
{
    public class LeaveRecordDto
    {
        public Guid Id { get; set; }
        public Guid? RequestId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateOnly LeaveDate { get; set; }
        public DateOnly ToDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public RequestStatus Stutas { get; set; }
        public decimal Days { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;

        public static Expression<Func<LeaveRecord, LeaveRecordDto>> ToDto =>
            lr => new LeaveRecordDto
            {
                Id = lr.Id,
                RequestId = lr.RequestId,
                EmployeeId = lr.EmployeeId,
                LeaveDate = lr.LeaveDate,
                ToDate = lr.ToDate,
                Reason = lr.Reason.ToString(),
                Days = lr.Days,
                Notes = lr.Notes,
                Stutas = lr.Request == null ? RequestStatus.Approved : lr.Request.Status,
                EmployeeName = lr.Employee.Name
            };

        public static LeaveRecordDto FromEntity(LeaveRecord lr) =>
             new LeaveRecordDto
             {
                 Id = lr.Id,
                 RequestId = lr.RequestId,
                 EmployeeId = lr.EmployeeId,
                 LeaveDate = lr.LeaveDate,
                 ToDate = lr.ToDate,
                 Reason = lr.Reason.ToString(),
                 Stutas = lr.Request == null ? RequestStatus.Approved : lr.Request.Status,
                 Days = lr.Days,
                 Notes = lr.Notes,
             };

    }
}
