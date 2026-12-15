using BrilliantSystem.Domain.Enums;
using FluentValidation;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.CreatePurchaseOrderRequest
{
    public class CreatePurchaseOrderRequestCommandValidator : AbstractValidator<CreatePurchaseOrderRequestCommand>
    {
        public CreatePurchaseOrderRequestCommandValidator()
        {
            RuleFor(x => x.PurchaseOrderType)
                .IsInEnum().WithMessage("Invalid purchase order type");

            RuleFor(x => x.SupplierId)
                .NotEmpty()
                .When(x => x.PurchaseOrderType == PurchaseOrderType.Warehouse)
                .WithMessage("Supplier is required for a warehouse purchase order");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("At least one item is required");

            RuleForEach(x => x.Items)
                .ChildRules(items =>
                {
                    items.RuleFor(i => i.ProductId).NotEmpty().WithMessage("Product Id Is Required");
                    items.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than zero");
                    items.RuleFor(i => i.Price).GreaterThan(0).WithMessage("Price must be greater than zero");
                });

            RuleFor(x => x.Payment)
                .NotEmpty().WithMessage("Payment is required")
                .MaximumLength(100).WithMessage("Payment must not exceed 100 characters");

        }
    }
}