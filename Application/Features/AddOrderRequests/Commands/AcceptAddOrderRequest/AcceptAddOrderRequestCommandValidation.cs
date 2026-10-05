using FluentValidation;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.AcceptAddOrderRequest
{
    public class AcceptAddOrderRequestCommandValidation : AbstractValidator<AcceptAddOrderRequestCommand>
    {
        public AcceptAddOrderRequestCommandValidation()
        {
            RuleFor(x => x.RequestId)
                .NotEqual(Guid.Empty).WithMessage("Request Id is required.");
            RuleFor(x => x.UserId)
                .NotEqual(Guid.Empty).WithMessage("User Id is required.");
            RuleFor(x => x.RoleName)
                .NotEmpty().WithMessage("Role Name is required.");
        }
    }
}
