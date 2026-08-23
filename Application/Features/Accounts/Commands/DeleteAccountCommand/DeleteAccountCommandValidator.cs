using FluentValidation;

namespace BrilliantSystem.Application.Features.Accounts.Commands.DeleteAccountCommand
{
    public class DeleteAccountCommandValidator : AbstractValidator<DeleteAccountCommand>
    {
        public DeleteAccountCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
