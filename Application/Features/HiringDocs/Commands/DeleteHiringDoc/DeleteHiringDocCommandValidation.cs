using FluentValidation;

namespace BrilliantSystem.Application.Features.HiringDocs.Commands.DeleteHiringDoc
{
    public class DeleteHiringDocCommandValidation : AbstractValidator<DeleteHiringDocCommand>
    {
        public DeleteHiringDocCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
