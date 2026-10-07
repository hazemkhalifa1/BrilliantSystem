using FluentValidation;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.CreateReleaseOrderRequest
{
    public class CreateReleaseOrderRequestCommandValidator : AbstractValidator<CreateReleaseOrderRequestCommand>
    {
        public CreateReleaseOrderRequestCommandValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("Customer Id Is Required");

            RuleFor(x => x.AddOrderItemDtos)
                .NotEmpty().WithMessage("Release order must contain at least one item");

            RuleForEach(x => x.AddOrderItemDtos).ChildRules(item =>
            {
                item.RuleFor(x => x.ProductId)
                    .NotEmpty().WithMessage("Product Id Is Required");

                item.RuleFor(x => x.WarehouseId)
                    .NotEmpty().WithMessage("Warehouse Id Is Required");

                item.RuleFor(x => x.Quantity)
                    .GreaterThan(0).WithMessage("Quantity must be greater than zero");
            });
        }
    }
}