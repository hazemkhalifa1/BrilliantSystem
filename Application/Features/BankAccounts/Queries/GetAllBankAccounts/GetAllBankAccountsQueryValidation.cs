using FluentValidation;

namespace BrilliantSystem.Application.Features.BankAccounts.Queries.GetAllBankAccounts
{
    public class GetAllBankAccountsQueryValidation : AbstractValidator<GetAllBankAccountsQuery>
    {
        public GetAllBankAccountsQueryValidation()
        {
            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1).WithMessage("Page must be greater than or equal to 1.");
            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100.");
        }
    }
}