using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ExitPermits.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.ExitPermits.Commands.UpdateExitPermit
{
    public record UpdateExitPermitCommand : IQuery<ExitPermitDto>
    {
        public Guid Id { get; set; }
        public DateOnly ExitPermitDate { get; set; }
        public ExitPermitType Type { get; set; }
        public double Houers { get; set; }
        public string Notes { get; set; } = string.Empty;
        public Guid EmployeeId { get; set; }

        public static ExitPermit ToEntity(UpdateExitPermitCommand command, ref ExitPermit entity)
        {
            entity.ExitPermitDate = command.ExitPermitDate;
            entity.Type = command.Type;
            entity.Houers = command.Houers;
            entity.Notes = command.Notes;
            entity.EmployeeId = command.EmployeeId;
            return entity;
        }
    }
}
