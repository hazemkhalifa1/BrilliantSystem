namespace BrilliantSystem.Application.Features.Shifts.Dtos
{
    public class ExceptionDayDto
    {
        public TimeOnly End { get; set; }
        public DayOfWeek Day { get; set; }
    }
}