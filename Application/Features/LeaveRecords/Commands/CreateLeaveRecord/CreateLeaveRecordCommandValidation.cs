using FluentValidation;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.CreateLeaveRecord
{
    public class CreateLeaveRecordCommandValidation : AbstractValidator<CreateLeaveRecordCommand>
    {
        public CreateLeaveRecordCommandValidation()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty().WithMessage("Employee Id is required");

            RuleFor(x => x.Days)
                .GreaterThan(0).WithMessage("Days must be greater than 0 ");

            RuleFor(x => x.LeaveDate)
                .NotEmpty().WithMessage("Leave Date is required");

            RuleFor(x => x.Reason)
                .IsInEnum().WithMessage("Reason is required");
        }
    }
}
