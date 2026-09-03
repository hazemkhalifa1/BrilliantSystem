using FluentValidation;

namespace BrilliantSystem.Application.Features.CashTransactions.Queries.GetCashTransactionById
{
    public class GetCashTransactionByIdQueryValidator : AbstractValidator<GetCashTransactionByIdQuery>
    {
        public GetCashTransactionByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
