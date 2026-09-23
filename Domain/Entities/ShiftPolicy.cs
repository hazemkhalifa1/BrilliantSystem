namespace BrilliantSystem.Domain.Entities
{
    public class ShiftPolicy : BaseEntity
    {
        public TimeOnly StartedFrom { get; set; }
        public int PeriodInMinutes { get; set; }
        public int ValueInMinutes { get; set; }
        public Guid? ShiftId { get; set; }
        public Shift? Shift { get; set; }
    }
}
