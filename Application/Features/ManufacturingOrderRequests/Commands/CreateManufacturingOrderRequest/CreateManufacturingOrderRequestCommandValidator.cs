using FluentValidation;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.CreateManufacturingOrderRequest
{
    public class CreateManufacturingOrderRequestCommandValidator : AbstractValidator<CreateManufacturingOrderRequestCommand>
    {
        public CreateManufacturingOrderRequestCommandValidator()
        {
            RuleFor(x => x.BOMListId)
                .NotEmpty().WithMessage("BOMList Id Is Required");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero");
        }
    }
}