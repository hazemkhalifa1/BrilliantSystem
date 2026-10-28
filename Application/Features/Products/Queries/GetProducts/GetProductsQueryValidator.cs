using FluentValidation;

namespace BrilliantSystem.Application.Features.Products.Queries;

public sealed class GetProductsQueryValidator : AbstractValidator<GetProductsQuery>
{
    private static readonly string[] SortableColumns =
    {
        "name", "internalcode", "externalcode", "brand", "type", "purchaseprice", "sellingprice", "stock"
    };

    public GetProductsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

        RuleFor(x => x.PageSize)
            .Must(n => n == int.MaxValue || (n >= 1 && n <= 500))
            .WithMessage("Page size must be between 1 and 500.");

        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("Search must not exceed 100 characters.");

        RuleFor(x => x.ProductType)
            .Must(t => string.IsNullOrWhiteSpace(t)
                       || t.Trim().Equals("FinalProduct", StringComparison.OrdinalIgnoreCase)
                       || t.Trim().Equals("SparePart", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Type must be FinalProduct or SparePart.");

        RuleFor(x => x.SortBy)
            .Must(s => string.IsNullOrWhiteSpace(s) || SortableColumns.Contains(s.Trim().ToLowerInvariant()))
            .WithMessage("Unknown sort column.");
    }
}
