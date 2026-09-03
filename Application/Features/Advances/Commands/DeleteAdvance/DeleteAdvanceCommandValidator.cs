using FluentValidation;

namespace BrilliantSystem.Application.Features.Advances.Commands.DeleteAdvance
{
    public class DeleteAdvanceCommandValidator : AbstractValidator<DeleteAdvanceCommand>
    {
        public DeleteAdvanceCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
