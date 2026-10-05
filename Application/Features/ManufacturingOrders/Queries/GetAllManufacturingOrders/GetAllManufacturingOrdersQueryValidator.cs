using FluentValidation;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Queries.GetAllManufacturingOrders
{
    public class GetAllManufacturingOrdersQueryValidator : AbstractValidator<GetAllManufacturingOrdersQuery>
    {
        public GetAllManufacturingOrdersQueryValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThan(0).WithMessage("Page must be greater than zero");

            RuleFor(x => x.PageSize)
                .GreaterThan(0).WithMessage("PageSize must be greater than zero");
        }
    }
}