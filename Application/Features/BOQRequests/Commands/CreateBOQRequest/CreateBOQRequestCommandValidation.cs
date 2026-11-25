using FluentValidation;

namespace BrilliantSystem.Application.Features.BOQRequests.Commands.CreateBOQRequest
{
    public class CreateBOQRequestCommandValidation : AbstractValidator<CreateBOQRequestCommand>
    {
        public CreateBOQRequestCommandValidation()
        {
            RuleFor(x => x.SalesDataId).NotEmpty().WithMessage("Sales data ID is required.");
        }
    }
}
