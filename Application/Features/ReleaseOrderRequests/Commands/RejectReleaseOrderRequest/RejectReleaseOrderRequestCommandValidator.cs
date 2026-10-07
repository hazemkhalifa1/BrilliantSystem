using FluentValidation;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.RejectReleaseOrderRequest
{
    public class RejectReleaseOrderRequestCommandValidator : AbstractValidator<RejectReleaseOrderRequestCommand>
    {
        public RejectReleaseOrderRequestCommandValidator()
        {
            RuleFor(x => x.RequestId)
                .NotEmpty().WithMessage("Request Id Is Required");

            RuleFor(x => x.RoleName)
                .NotEmpty().WithMessage("Role Name Is Required");
        }
    }
}