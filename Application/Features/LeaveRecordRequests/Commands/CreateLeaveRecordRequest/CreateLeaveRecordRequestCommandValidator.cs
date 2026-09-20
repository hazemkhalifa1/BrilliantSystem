using FluentValidation;

namespace BrilliantSystem.Application.Features.LeaveRecordRequests.Commands.CreateLeaveRecordRequest
{
    public class CreateLeaveRecordRequestCommandValidator : AbstractValidator<CreateLeaveRecordRequestCommand>
    {
        public CreateLeaveRecordRequestCommandValidator()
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
