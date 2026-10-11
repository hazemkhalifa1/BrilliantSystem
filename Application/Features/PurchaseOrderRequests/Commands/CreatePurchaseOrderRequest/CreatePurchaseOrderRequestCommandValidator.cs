using FluentValidation;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.CreatePurchaseOrderRequest
{
    public class CreatePurchaseOrderRequestCommandValidator : AbstractValidator<CreatePurchaseOrderRequestCommand>
    {
        public CreatePurchaseOrderRequestCommandValidator()
        {
            RuleFor(x => x.SupplierId)
                .NotEmpty().WithMessage("Supplier Id Is Required");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("At least one item is required");

            RuleForEach(x => x.Items)
                .ChildRules(items =>
                {
                    items.RuleFor(i => i.ProductId).NotEmpty().WithMessage("Product Id Is Required");
                    items.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than zero");
                    items.RuleFor(i => i.Price).GreaterThanOrEqualTo(0).WithMessage("Price must not be negative");
                });
        }
    }
}