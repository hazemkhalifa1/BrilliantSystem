using FluentValidation;

namespace BrilliantSystem.Application.Features.HiringDocs.Commands.UpdateHiringDoc
{
    public class UpdateHiringDocCommandValidation : AbstractValidator<UpdateHiringDocCommand>
    {
        public UpdateHiringDocCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.HiringDocTypeId).NotEmpty();
        }
    }
}
