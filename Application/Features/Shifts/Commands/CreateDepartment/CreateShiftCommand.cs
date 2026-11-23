using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Shifts.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Shifts.Commands.CreateShift
{
    public record CreateShiftCommand : IQuery<ShiftDto>
    {
        public string Name { get; set; } = string.Empty;
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }
        public int LateGracePeriod { get; set; }
        public int EarlyGracePeriod { get; set; }
        public List<CreateShiftPolicyCommand> ShiftPolicyCommands { get; set; } = new List<CreateShiftPolicyCommand>();
        public List<CreateExceptionDayCommand> CreateExceptionDayCommands { get; set; } = new List<CreateExceptionDayCommand>();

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
                }).ToList(),
                ExceptionDays = command.CreateExceptionDayCommands.Select(ed => new ExceptionDay
                {

                    Day = ed.Day,
                    End = ed.End,
                    DayType = ed.DayType
                }).ToList()
            };
        }
    }

    public class CreateExceptionDayCommand
    {
        public DayOfWeek Day { get; set; }
        public TimeOnly End { get; set; }
        public ShiftDayType DayType { get; set; }
    }
}
