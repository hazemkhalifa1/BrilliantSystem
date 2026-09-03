using FluentValidation;

namespace BrilliantSystem.Application.Features.Advances.Query.GetAdvancyById
{
    public class GetAdvanceByIdQueryValidator : AbstractValidator<GetAdvanceByIdQuery>
    {
        public GetAdvanceByIdQueryValidator()
        {
            RuleFor(x => x.Id);
        }
    }
}
