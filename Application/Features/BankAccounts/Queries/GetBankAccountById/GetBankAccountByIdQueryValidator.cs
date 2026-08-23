using FluentValidation;

namespace BrilliantSystem.Application.Features.BankAccounts.Queries.GetBankAccountById
{
    public class GetBankAccountByIdQueryValidator : AbstractValidator<GetBankAccountByIdQuery>
    {
        public GetBankAccountByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Bank account Id is required.");
        }
    }
}