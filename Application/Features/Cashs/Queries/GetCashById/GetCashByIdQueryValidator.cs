using FluentValidation;

namespace BrilliantSystem.Application.Features.Cashs.Queries.GetCashById
{
    public class GetCashByIdQueryValidator : AbstractValidator<GetCashByIdQuery>
    {
        public GetCashByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
