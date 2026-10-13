using FluentValidation;

namespace BrilliantSystem.Application.Features.Projects.Queries;

public sealed class GetProjectByIdQueryValidator : AbstractValidator<GetProjectByIdQuery>
{
    public GetProjectByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Project id is required.");
    }
}