using FluentValidation;

namespace BrilliantSystem.Application.Features.AddOrders.Queries.GetAllAddOrders
{
    public class GetAllAddOrdersQueryValidation : AbstractValidator<GetAllAddOrdersQuery>
    {
        public GetAllAddOrdersQueryValidation()
        {
            RuleFor(x => x.Page)
                .GreaterThan(0).WithMessage("Page must be greater than zero");

            RuleFor(x => x.PageSize)
                .GreaterThan(0).WithMessage("PageSize must be greater than zero");
        }
    }
}
