using FluentValidation;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Queries.GetManufacturingOrderById
{
    public class GetManufacturingOrderByIdQueryValidator : AbstractValidator<GetManufacturingOrderByIdQuery>
    {
        public GetManufacturingOrderByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id Is Required");
        }
    }
}