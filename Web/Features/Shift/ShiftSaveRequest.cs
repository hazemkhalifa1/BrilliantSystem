namespace BrilliantSystem.Web.Models
{
    public class ShiftSaveRequest
    {
        public string Name { get; set; } = string.Empty;
        public int LateGracePeriod { get; set; }
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }
    }
}
