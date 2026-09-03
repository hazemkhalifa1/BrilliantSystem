using FluentValidation;

namespace BrilliantSystem.Application.Features.CashTransactions.Commands.CreateCashTransaction
{
    public class CreateCashTransactionCommandValidator : AbstractValidator<CreateCashTransactionCommand>
    {
        public CreateCashTransactionCommandValidator()
        {
            RuleFor(x => x.CashId).NotEmpty();
            RuleFor(x => x.TransactionType).IsInEnum();
            RuleFor(x => x.AccountId).NotEmpty();
            RuleFor(x => x.Amount).NotEmpty().GreaterThan(0).Equal(x => x.CashTransactionMonetaryCategories.Sum(c => c.Amount * c.Category));
            RuleFor(x => x.Date).NotEmpty();
            RuleFor(x => x.Description).NotEmpty();
            RuleFor(x => x.DocNum).NotEmpty();
        }
    }
}
