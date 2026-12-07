using FluentValidation;

namespace BrilliantSystem.Application.Features.Sectors.Commands.DeleteSector
{
    public class DeleteSectorCommandValidation : AbstractValidator<DeleteSectorCommand>
    {
        public DeleteSectorCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Sector Id is required.");
        }
    }
}
