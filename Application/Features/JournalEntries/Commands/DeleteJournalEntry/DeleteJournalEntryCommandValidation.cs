using FluentValidation;

namespace BrilliantSystem.Application.Features.JournalEntries.Commands.DeleteJournalEntry
{
    public class DeleteJournalEntryCommandValidation : AbstractValidator<DeleteJournalEntryCommand>
    {
        public DeleteJournalEntryCommandValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Journal entry ID is required.");
        }
    }
}
