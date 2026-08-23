using FluentValidation;

namespace BrilliantSystem.Application.Features.Suppliers.Queries.GetSupplierById
{
    public class GetSupplierByIdQueryValidation : AbstractValidator<GetSupplierByIdQuery>
    {
        public GetSupplierByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
