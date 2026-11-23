namespace BrilliantSystem.Web.Models
{
    public class ShiftDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int LateGracePeriod { get; set; }
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }
        public int EarlyGracePeriod { get; set; }
        public List<ShiftPolicyDto> ShiftPolicyiesDto { get; set; } = new();
        public List<ExceptionDayDto> ExceptionDaysDto { get; set; } = new();
    }

    public class ShiftPolicyDto
    {
        public Guid Id { get; set; }
        public TimeOnly StartedFrom { get; set; }
        public int PeriodInMinutes { get; set; }
        public int ValueInMinutes { get; set; }
    }

    public class ShiftName
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ExceptionDayDto
    {
        public Guid Id { get; set; }
        public DayOfWeek Day { get; set; }
        public int DayType { get; set; }
        public TimeOnly End { get; set; }
    }
}
