using FluentValidation;

namespace BrilliantSystem.Application.Features.LeaveRecords.Queries.GetAllLeaveRecords
{
    public class GetAllLeaveRecordsQueryValidation : AbstractValidator<GetAllLeaveRecordsQuery>
    {
        public GetAllLeaveRecordsQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
            RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0.");
        }
    }
}
