using FluentValidation;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Queries
{
    public class GetManufacturingOrderRequestQueryValidation : AbstractValidator<GetManufacturingOrderRequestQuery>
    {
        public GetManufacturingOrderRequestQueryValidation()
        {
            RuleFor(x => x.RequestId)
                .NotEmpty().WithMessage("Request Id Is Required");
        }
    }
}