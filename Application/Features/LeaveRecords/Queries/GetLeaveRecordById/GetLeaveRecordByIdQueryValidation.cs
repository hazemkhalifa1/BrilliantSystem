using FluentValidation;

namespace BrilliantSystem.Application.Features.LeaveRecords.Queries.GetLeaveRecordById
{
    public class GetLeaveRecordByIdQueryValidation : AbstractValidator<GetLeaveRecordByIdQuery>
    {
        public GetLeaveRecordByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
