namespace BrilliantSystem.Web.Models
{
    public class ShiftSaveRequest
    {
        public string Name { get; set; } = string.Empty;
        public int LateGracePeriod { get; set; }
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }
        public int EarlyGracePeriod { get; set; }
        public List<ShiftPolicySaveRequest> ShiftPolicyCommands { get; set; } = new();
        public List<CreateExceptionDaySaveRequest> CreateExceptionDayCommands { get; set; } = new();
        public List<UpdateExceptionDaySaveRequest> UpdateExceptionDayCommands { get; set; } = new();
    }

    public class ShiftPolicySaveRequest
    {
        public Guid? Id { get; set; }
        public TimeOnly StartedFrom { get; set; }
        public int PeriodInMinutes { get; set; }
        public int ValueInMinutes { get; set; }
    }

    public class CreateExceptionDaySaveRequest
    {
        public DayOfWeek Day { get; set; }
        public int DayType { get; set; }
        public TimeOnly End { get; set; }
    }

    public class UpdateExceptionDaySaveRequest
    {
        public Guid? Id { get; set; }
        public DayOfWeek Day { get; set; }
        public int DayType { get; set; }
        public TimeOnly End { get; set; }
    }
}
