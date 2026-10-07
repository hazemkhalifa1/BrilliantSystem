using FluentValidation;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.CancelAddOrder
{
    public class CancelAddOrderCommandValidator : AbstractValidator<CancelAddOrderCommand>
    {
        public CancelAddOrderCommandValidator()
        {
            RuleFor(x => x.AddOrderId)
                .NotEmpty().WithMessage("AddOrder Id Is Required");
        }
    }
}