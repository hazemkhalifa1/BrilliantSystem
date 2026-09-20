using FluentValidation;

namespace BrilliantSystem.Application.Features.Workflows.Queries.GetWorkflowById
{
    public class GetWorkflowByIdQueryValidation : AbstractValidator<GetWorkflowByIdQuery>
    {
        public GetWorkflowByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Workflow Id is required.");
        }
    }
}
