using FluentValidation;

namespace BrilliantSystem.Application.Features.Suppliers.Queries.GetAllSuppliers
{
    public class GetAllSuppliersQueryValidation : AbstractValidator<GetAllSuppliersQuery>
    {
        public GetAllSuppliersQueryValidation()
        {
            RuleFor(x => x.Search)
                .MaximumLength(100);
            RuleFor(x => x.PageSize)
                .LessThanOrEqualTo(100);
        }
    }
}
