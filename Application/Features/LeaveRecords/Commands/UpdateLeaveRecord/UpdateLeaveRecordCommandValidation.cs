using FluentValidation;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.UpdateLeaveRecord
{
    public class UpdateLeaveRecordCommandValidation : AbstractValidator<UpdateLeaveRecordCommand>
    {
        public UpdateLeaveRecordCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.EmployeeId).NotEmpty();
            RuleFor(x => x.Days).GreaterThan(0);
            RuleFor(x => x.LeaveDate).NotEmpty();
            RuleFor(x => x.Reason).IsInEnum().WithMessage("Reason is required");
        }
    }
}
