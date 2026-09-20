using FluentValidation;

namespace BrilliantSystem.Application.Features.LeaveRecordRequests.Commands.CancelLeaveRecordRequest
{
    public class CancelLeaveRecordRequestCommandValidator : AbstractValidator<CancelLeaveRecordRequestCommand>
    {
        public CancelLeaveRecordRequestCommandValidator()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty().WithMessage("Employee Id is required");

            RuleFor(x => x.RequestId)
                .NotEmpty().WithMessage("Employee Id is required");

        }
    }
}