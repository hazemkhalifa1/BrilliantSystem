using FluentValidation;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Commands.DeleteHiringDocType
{
    public class DeleteHiringDocTypeCommandValidation : AbstractValidator<DeleteHiringDocTypeCommand>
    {
        public DeleteHiringDocTypeCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
