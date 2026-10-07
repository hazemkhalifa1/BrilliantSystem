using FluentValidation;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Queries.GetAllReleaseOrders
{
    public class GetAllReleaseOrdersQueryValidation : AbstractValidator<GetAllReleaseOrdersQuery>
    {
        public GetAllReleaseOrdersQueryValidation()
        {
            RuleFor(x => x.Page)
                .GreaterThan(0).WithMessage("Page must be greater than zero");

            RuleFor(x => x.PageSize)
                .GreaterThan(0).WithMessage("PageSize must be greater than zero");
        }
    }
}