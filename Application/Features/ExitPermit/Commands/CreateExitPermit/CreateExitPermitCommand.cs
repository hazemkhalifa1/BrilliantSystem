using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ExitPermits.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.ExitPermits.Commands.CreateExitPermit
{
    public record CreateExitPermitCommand : IQuery<ExitPermitDto>
    {
        public DateOnly ExitPermitDate { get; set; }
        public ExitPermitType Type { get; set; }
        public double Houers { get; set; }
        public string Notes { get; set; } = string.Empty;
        public Guid EmployeeId { get; set; }

        public static ExitPermit ToEntity(CreateExitPermitCommand command)
        {
            return new ExitPermit
            {
                ExitPermitDate = command.ExitPermitDate,
                Type = command.Type,
                Houers = command.Houers,
                Notes = command.Notes,
                EmployeeId = command.EmployeeId
            };
        }
    }
}
