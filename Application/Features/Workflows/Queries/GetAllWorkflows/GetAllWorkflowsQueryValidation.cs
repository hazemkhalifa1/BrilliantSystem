using FluentValidation;

namespace BrilliantSystem.Application.Features.Workflows.Queries.GetAllWorkflows
{
    public class GetAllWorkflowsQueryValidation : AbstractValidator<GetAllWorkflowsQuery>
    {
        public GetAllWorkflowsQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(0);
            RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1);
            RuleFor(x => x.Search).MaximumLength(100);
        }
    }
}
