namespace BrilliantSystem.Application.Features.Shifts.Commands.CreateShift
{
    public class CreateShiftPolicyCommand
    {
        public TimeOnly StartedFrom { get; set; }
        public int PeriodInMinutes { get; set; }
        public int ValueInMinutes { get; set; }
    }
}