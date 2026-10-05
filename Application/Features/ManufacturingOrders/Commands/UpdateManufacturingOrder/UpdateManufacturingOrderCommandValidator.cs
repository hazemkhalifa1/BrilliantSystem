using FluentValidation;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Commands.UpdateManufacturingOrder
{
    public class UpdateManufacturingOrderCommandValidator : AbstractValidator<UpdateManufacturingOrderCommand>
    {
        public UpdateManufacturingOrderCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id Is Required");

            RuleFor(x => x.BOMListId)
                .NotEmpty().WithMessage("Product Id Is Required");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero");
        }
    }
}