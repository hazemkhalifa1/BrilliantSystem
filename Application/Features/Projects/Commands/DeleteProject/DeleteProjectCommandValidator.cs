using FluentValidation;

namespace BrilliantSystem.Application.Features.Projects.Commands;

public sealed class DeleteProjectCommandValidator : AbstractValidator<DeleteProjectCommand>
{
    public DeleteProjectCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Project id is required.");
    }
}