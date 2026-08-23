using FluentValidation;

namespace BrilliantSystem.Application.Features.Accounts.Commands.CreateAccountCommand
{
    public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
    {
        public CreateAccountCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Leval).NotEmpty().GreaterThan(1);
            RuleFor(x => x.PearntCode).NotEmpty().GreaterThan(1);
            RuleFor(x => x.AccountType).NotEmpty();
        }
    }
}
