using FluentValidation;

namespace BrilliantSystem.Application.Features.JournalEntries.Commands.EditJournalEntry
{
    public class EditJournalEntryCommandValidation : AbstractValidator<EditJournalEntryCommand>
    {
        public EditJournalEntryCommandValidation()
        {
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required.")
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
            RuleFor(x => x.Date).NotEmpty().WithMessage("Date is required.");
            RuleFor(x => x.SourceType).IsInEnum().WithMessage("Invalid source type.");
            RuleFor(x => x.JournalEntryLines).NotEmpty().WithMessage("At least one journal entry line is required.");
        }
    }

    public class EditJournalEntryLineCommandValidation : AbstractValidator<EditJournalEntryLineCommand>
    {
        public EditJournalEntryLineCommandValidation()
        {
            RuleFor(x => x.AccountId).NotEmpty().WithMessage("AccountId is required.");
            RuleFor(x => x.Debit).GreaterThanOrEqualTo(0).WithMessage("Debit must be greater than or equal to 0.");
            RuleFor(x => x.Credit).GreaterThanOrEqualTo(0).WithMessage("Credit must be greater than or equal to 0.");
            RuleFor(x => x.Description).MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
            RuleFor(x => x).Must(x => x.Debit > 0 || x.Credit > 0).WithMessage("Either Debit or Credit must be greater than 0.");
            RuleFor(x => x).Must(x => x.Debit == 0 || x.Credit == 0).WithMessage("Debit and Credit cannot both be greater than 0.");
        }
    }
}
