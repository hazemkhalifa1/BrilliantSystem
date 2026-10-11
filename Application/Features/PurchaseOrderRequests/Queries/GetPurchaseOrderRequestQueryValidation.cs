using FluentValidation;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Queries
{
    public class GetPurchaseOrderRequestQueryValidation : AbstractValidator<GetPurchaseOrderRequestQuery>
    {
        public GetPurchaseOrderRequestQueryValidation()
        {
            RuleFor(x => x.RequestId)
                .NotEmpty().WithMessage("Request Id Is Required");
        }
    }
}