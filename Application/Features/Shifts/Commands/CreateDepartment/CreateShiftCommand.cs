using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Shifts.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.Shifts.Commands.CreateShift
{
    public record CreateShiftCommand : IQuery<ShiftDto>
    {
        public string Name { get; set; } = string.Empty;
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }
        public int LateGracePeriod { get; set; }
        public List<CreateShiftPolicyCommand> ShiftPolicyCommands { get; set; } = new List<CreateShiftPolicyCommand>();

        public static Shift ToEntity(CreateShiftCommand command)
        {
            return new Shift
            {
                Name = command.Name,
                Start = command.Start,
                End = command.End,
                LateGracePeriod = command.LateGracePeriod,
                ShiftPolicyies = command.ShiftPolicyCommands.Select(sp => new ShiftPolicy
                {
                    PeriodInMinutes = sp.PeriodInMinutes,
                    ValueInMinutes = sp.ValueInMinutes,
                    StartedFrom = sp.StartedFrom,
                }).ToList()
            };
        }
    }
}
