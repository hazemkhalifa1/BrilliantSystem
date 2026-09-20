using FluentValidation;

namespace BrilliantSystem.Application.Features.LeaveRecordRequests.Queries
{
    public class GetLeaveRequestQueryValidation : AbstractValidator<GetLeaveRequestQuery>
    {
        public GetLeaveRequestQueryValidation()
        {
            RuleFor(x => x.RequestId)
                .NotEmpty().WithMessage("Request Id Is Required");
        }
    }
}
