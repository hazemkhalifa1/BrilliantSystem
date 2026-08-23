using FluentValidation;

namespace BrilliantSystem.Application.Features.HiringDocs.Commands.CreateHiringDoc
{
    public class CreateHiringDocCommandValidation : AbstractValidator<CreateHiringDocCommand>
    {
        public CreateHiringDocCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty();

            RuleFor(x => x.HiringDocTypeId)
                .NotEmpty();
        }
    }
}
