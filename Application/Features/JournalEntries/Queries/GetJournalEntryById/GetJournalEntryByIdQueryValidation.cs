using FluentValidation;

namespace BrilliantSystem.Application.Features.JournalEntries.Queries.GetJournalEntryById
{
    public class GetJournalEntryByIdQueryValidation : AbstractValidator<GetJournalEntryByIdQuery>
    {
        public GetJournalEntryByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
