namespace BrilliantSystem.Application.Features.Shifts.Commands.UpdateShift
{
    public class UpdateShiftPolicyCommand
    {
        public Guid? Id { get; set; }
        public TimeOnly StartedFrom { get; set; }
        public int PeriodInMinutes { get; set; }
        public int ValueInMinutes { get; set; }
    }
}