using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class ExceptionDay : BaseEntity
    {
        public DayOfWeek Day { get; set; }
        public ShiftDayType DayType { get; set; }
        public TimeOnly End { get; set; }
        public Guid ShiftId { get; set; }
        public Shift? Shift { get; set; }
    }
}