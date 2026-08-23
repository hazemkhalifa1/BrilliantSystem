using FluentValidation;

namespace BrilliantSystem.Application.Features.Banks.Queries.GetBankById
{
    public class GetBankByIdQueryValidator : AbstractValidator<GetBankByIdQuery>
    {
        public GetBankByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Bank Id is required.");
        }
    }
}