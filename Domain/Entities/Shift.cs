namespace BrilliantSystem.Domain.Entities
{
    public class Shift : BaseEntity
    {
        public string Name { get; set; } = null!;
        public TimeOnly Start { get; set; }
        public int LateGracePeriod { get; set; }
        public TimeOnly End { get; set; }
        public int EarlyGracePeriod { get; set; }
        public List<Employee> Employees { get; set; } = null!;
        public List<ShiftPolicy> ShiftPolicyies { get; set; } = new List<ShiftPolicy>();
        public List<ExceptionDay> ExceptionDays { get; set; } = new List<ExceptionDay>();
    }
}
