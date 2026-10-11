using FluentValidation;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.CancelPurchaseOrderRequest
{
    public class CancelPurchaseOrderRequestCommandValidator : AbstractValidator<CancelPurchaseOrderRequestCommand>
    {
        public CancelPurchaseOrderRequestCommandValidator()
        {
            RuleFor(x => x.PurchaseOrderId)
                .NotEmpty().WithMessage("Purchase Order Id is required.");
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User Id is required.");
        }
    }
}