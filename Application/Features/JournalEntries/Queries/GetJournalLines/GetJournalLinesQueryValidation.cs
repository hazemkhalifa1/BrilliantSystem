using FluentValidation;

namespace BrilliantSystem.Application.Features.JournalEntries.Queries.GetJournalLines
{
    public class GetJournalLinesQueryValidation : AbstractValidator<GetJournalLinesQuery>
    {
        public GetJournalLinesQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 200);
        }
    }
}
