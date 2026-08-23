using FluentValidation;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.CreateLeaveRecord
{
    public class CreateLeaveRecordCommandValidation : AbstractValidator<CreateLeaveRecordCommand>
    {
        public CreateLeaveRecordCommandValidation()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty();

            RuleFor(x => x.Days)
                .GreaterThan(0);

            RuleFor(x => x.LeaveDate)
                .NotEmpty();
        }
    }
}
