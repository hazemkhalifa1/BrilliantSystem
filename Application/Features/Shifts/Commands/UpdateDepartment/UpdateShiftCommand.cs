using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Shifts.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Shifts.Commands.UpdateShift
{
    public record UpdateShiftCommand : IQuery<ShiftDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }
        public int LateGracePeriod { get; set; }
        public int EarlyGracePeriod { get; set; }
        public List<UpdateShiftPolicyCommand> ShiftPolicyCommands { get; set; } = new List<UpdateShiftPolicyCommand>();
        public List<UpdateExceptionDayCommand> UpdateExceptionDayCommands { get; set; } = new List<UpdateExceptionDayCommand>();
    }

    public class UpdateExceptionDayCommand
    {
        public Guid? Id { get; set; }
        public DayOfWeek Day { get; set; }
        public ShiftDayType DayType { get; set; }
        public TimeOnly End { get; set; }
    }
}
