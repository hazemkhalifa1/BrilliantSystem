using FluentValidation;

namespace BrilliantSystem.Application.Features.Sectors.Commands.UpdateSector
{
    public class UpdateSectorCommandValidation : AbstractValidator<UpdateSectorCommand>
    {
        public UpdateSectorCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Sector name is required.")
                .MaximumLength(100).WithMessage("Sector name must not exceed 100 characters.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Sector ID is required.");
        }
    }
}
