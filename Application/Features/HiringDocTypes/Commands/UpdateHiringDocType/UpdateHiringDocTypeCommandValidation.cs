using FluentValidation;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Commands.UpdateHiringDocType
{
    public class UpdateHiringDocTypeCommandValidation : AbstractValidator<UpdateHiringDocTypeCommand>
    {
        public UpdateHiringDocTypeCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty();
        }
    }
}
