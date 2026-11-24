using FluentValidation;

namespace BrilliantSystem.Application.Features.SalesDatas.Queries.GetAllSalesData
{
    public class GetAllSalesDataQueryValidation : AbstractValidator<GetAllSalesDataQuery>
    {
        public GetAllSalesDataQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
            RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0.");
        }
    }
}
