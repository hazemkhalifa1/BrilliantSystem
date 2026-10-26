using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.ExitPermits.Dtos
{
    public class ExitPermitDto
    {
        public Guid Id { get; set; }
        public Guid? RequestId { get; set; }
        public DateOnly ExitPermitDate { get; set; }
        public ExitPermitType Type { get; set; }
        public RequestStatus Stutas { get; set; }
        public double Houers { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;

        public static Expression<Func<ExitPermit, ExitPermitDto>> ToDto =>
            lr => new ExitPermitDto
            {
                Id = lr.Id,
                RequestId = lr.RequestId,
                ExitPermitDate = lr.ExitPermitDate,
                Type = lr.Type,
                Houers = lr.Houers,
                Notes = lr.Notes,
                Stutas = lr.Request == null ? RequestStatus.Approved : lr.Request.Status,
                EmployeeName = lr.Employee.Name
            };

        public static ExitPermitDto FromEntity(ExitPermit lr) =>
             new ExitPermitDto
             {
                 Id = lr.Id,
                 RequestId = lr.RequestId,
                 ExitPermitDate = lr.ExitPermitDate,
                 Type = lr.Type,
                 Stutas = lr.Request == null ? RequestStatus.Approved : lr.Request.Status,
                 Houers = lr.Houers,
                 Notes = lr.Notes,
             };

    }
}
