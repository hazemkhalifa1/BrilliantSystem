using FluentValidation;

namespace BrilliantSystem.Application.Features.Brands.Queries.GetAllBrands
{
    public class GetAllBrandsQueryValidation : AbstractValidator<GetAllBrandsQuery>
    {
        public GetAllBrandsQueryValidation()
        {
            RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.Search)
                .MaximumLength(100).WithMessage("Search must not exceed 100 characters.");
        }
    }
}
