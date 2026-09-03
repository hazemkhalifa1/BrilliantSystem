using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.LeaveRecords.Dtos
{
    public class LeaveRecordDto
    {
        public Guid Id { get; set; }
        public DateOnly LeaveDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public int Days { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;

        public static Expression<Func<LeaveRecord, LeaveRecordDto>> ToDto =>
            lr => new LeaveRecordDto
            {
                Id = lr.Id,
                LeaveDate = lr.LeaveDate,
                Reason = lr.Reason.ToString(),
                Days = lr.Days,
                Notes = lr.Notes,
                EmployeeName = lr.Employee.Name
            };

        public static LeaveRecordDto FromEntity(LeaveRecord lr) =>
             new LeaveRecordDto
             {
                 Id = lr.Id,
                 LeaveDate = lr.LeaveDate,
                 Reason = lr.Reason.ToString(),
                 Days = lr.Days,
                 Notes = lr.Notes,
             };

    }
}
