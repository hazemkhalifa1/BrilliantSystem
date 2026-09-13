using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Shifts.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.Shifts.Commands.UpdateShift
{
    public record UpdateShiftCommand : IQuery<ShiftDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }
        public int LateGracePeriod { get; set; }

        public static Shift ToEntity(UpdateShiftCommand command, ref Shift entity)
        {
            entity.Name = command.Name;
            entity.Start = command.Start;
            entity.End = command.End;
            entity.LateGracePeriod = command.LateGracePeriod;
            return entity;
        }
    }
}
