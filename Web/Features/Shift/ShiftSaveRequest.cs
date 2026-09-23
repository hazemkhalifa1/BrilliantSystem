namespace BrilliantSystem.Web.Models
{
    public class ShiftSaveRequest
    {
        public string Name { get; set; } = string.Empty;
        public int LateGracePeriod { get; set; }
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }
        public List<ShiftPolicySaveRequest> ShiftPolicyCommands { get; set; } = new();
    }

    public class ShiftPolicySaveRequest
    {
        public Guid? Id { get; set; }
        public TimeOnly StartedFrom { get; set; }
        public int PeriodInMinutes { get; set; }
        public int ValueInMinutes { get; set; }
    }
}
