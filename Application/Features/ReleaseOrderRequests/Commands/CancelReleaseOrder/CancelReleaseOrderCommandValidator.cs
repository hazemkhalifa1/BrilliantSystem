using FluentValidation;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.CancelReleaseOrder
{
    public class CancelReleaseOrderCommandValidator : AbstractValidator<CancelReleaseOrderCommand>
    {
        public CancelReleaseOrderCommandValidator()
        {
            RuleFor(x => x.ReleaseOrderId)
                .NotEmpty().WithMessage("ReleaseOrder Id Is Required");
        }
    }
}