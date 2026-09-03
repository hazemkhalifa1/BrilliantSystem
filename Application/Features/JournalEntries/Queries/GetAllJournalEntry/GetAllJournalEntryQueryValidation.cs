using FluentValidation;

namespace BrilliantSystem.Application.Features.JournalEntries.Queries.GetAllJournalEntry
{
    public class GetAllJournalEntryQueryValidation : AbstractValidator<GetAllJournalEntryQuery>
    {
        public GetAllJournalEntryQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
            RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0.");
        }
    }
}
