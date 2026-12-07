using FluentValidation;

namespace BrilliantSystem.Application.Features.Sectors.Commands.CreateSector
{
    public class CreateSectorCommandValidator : AbstractValidator<CreateSectorCommand>
    {
        public CreateSectorCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Sector name is required.")
                .MaximumLength(100).WithMessage("Sector name cannot exceed 100 characters.");
        }
    }
}
