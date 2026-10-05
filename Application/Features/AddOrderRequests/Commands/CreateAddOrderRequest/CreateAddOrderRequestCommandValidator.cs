using FluentValidation;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.CreateAddOrderRequest
{
    public class CreateAddOrderRequestCommandValidator : AbstractValidator<CreateAddOrderRequestCommand>
    {
        public CreateAddOrderRequestCommandValidator()
        {
            RuleFor(x => x.AddOrderItemDtos)
                .NotEmpty().WithMessage("Add order must contain at least one item");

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
