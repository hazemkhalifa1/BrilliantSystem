using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Shifts.Dtos
{
    public class ExceptionDayDto
    {
        public Guid Id { get; set; }
        public TimeOnly End { get; set; }
        public DayOfWeek Day { get; set; }
        public ShiftDayType DayType { get; set; }
    }
}