using FluentValidation;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Queries.GetAddOrderRequest
{
    public class GetAddOrderRequestQueryValidation : AbstractValidator<GetAddOrderRequestQuery>
    {
        public GetAddOrderRequestQueryValidation()
        {
            RuleFor(x => x.RequestId)
                .NotEmpty().WithMessage("Request Id Is Required");
        }
    }
}