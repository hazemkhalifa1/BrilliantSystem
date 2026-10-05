using FluentValidation;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.CancelManufacturingOrderRequest
{
    public class CancelManufacturingOrderRequestCommandValidator : AbstractValidator<CancelManufacturingOrderRequestCommand>
    {
        public CancelManufacturingOrderRequestCommandValidator()
        {
            RuleFor(x => x.ManufactoringOrderId)
                .NotEmpty().WithMessage("Manufacturing Order Id is required.");
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User Id is required.");
        }
    }
}
