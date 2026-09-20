using FluentValidation;

namespace BrilliantSystem.Application.Features.Requests.Queries.GetAllRequests
{
    public class GetAllRequestsQueryValidation : AbstractValidator<GetAllRequestsQuery>
    {
        public GetAllRequestsQueryValidation()
        {
            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 500).WithMessage("Page size must be between 1 and 500.");

            RuleFor(x => x.Search)
                .MaximumLength(100).WithMessage("Search must not exceed 100 characters.");
        }
    }
}
