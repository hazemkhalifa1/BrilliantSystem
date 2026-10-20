using FluentValidation;

namespace BrilliantSystem.Application.Features.Products.Queries;

public sealed class GetProductsQueryValidator : AbstractValidator<GetProductsQuery>
{
    public GetProductsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

        RuleFor(x => x.PageSize)
            .Must(n => n == int.MaxValue || (n >= 1 && n <= 500))
            .WithMessage("Page size must be between 1 and 500.");

        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("Search must not exceed 100 characters.");
    }
}
