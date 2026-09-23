namespace BrilliantSystem.Application.Features.Shifts.Dtos
{
    public class ShiftPolicyDto
    {
        public Guid Id { get; set; }
        public TimeOnly StartedFrom { get; set; }
        public int PeriodInMinutes { get; set; }
        public int ValueInMinutes { get; set; }
    }
}