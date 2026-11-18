using FluentValidation;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Queries.GetAllContractRenews
{
    public class GetAllContractRenewsQueryValidation : AbstractValidator<GetAllContractRenewsQuery>
    {
        public GetAllContractRenewsQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
            RuleFor(x => x.PageSize).InclusiveBetween(1, 500).WithMessage("PageSize must be between 1 and 500.");
        }
    }
}
