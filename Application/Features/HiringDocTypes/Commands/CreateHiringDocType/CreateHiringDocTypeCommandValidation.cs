using FluentValidation;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Commands.CreateHiringDocType
{
    public class CreateHiringDocTypeCommandValidation : AbstractValidator<CreateHiringDocTypeCommand>
    {
        public CreateHiringDocTypeCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty();
        }
    }
}
