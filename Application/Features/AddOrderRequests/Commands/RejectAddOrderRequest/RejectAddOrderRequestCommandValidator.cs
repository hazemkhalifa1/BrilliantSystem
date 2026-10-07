using FluentValidation;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.RejectAddOrderRequest
{
    public class RejectAddOrderRequestCommandValidator : AbstractValidator<RejectAddOrderRequestCommand>
    {
        public RejectAddOrderRequestCommandValidator()
        {
            RuleFor(x => x.RequestId)
                .NotEmpty().WithMessage("Request Id Is Required");

            RuleFor(x => x.RoleName)
                .NotEmpty().WithMessage("Role Name Is Required");
        }
    }
}