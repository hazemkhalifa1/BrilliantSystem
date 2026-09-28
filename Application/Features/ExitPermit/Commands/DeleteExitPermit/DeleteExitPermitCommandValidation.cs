using FluentValidation;

namespace BrilliantSystem.Application.Features.ExitPermits.Commands.DeleteExitPermit
{
    public class DeleteExitPermitCommandValidation : AbstractValidator<DeleteExitPermitCommand>
    {
        public DeleteExitPermitCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
