using FluentValidation;

namespace BrilliantSystem.Application.Features.Attendance.Commands.EditDailyLogById
{
    public class EditDailyLogByIdCommandValidator : AbstractValidator<EditDailyLogByIdCommand>
    {
        public EditDailyLogByIdCommandValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid status value.");
            RuleFor(x => x.Notes)
                .MaximumLength(250).WithMessage("Notes must not exceed 250 characters.");
            RuleFor(x => x)
                .Must(x => x.Id != Guid.Empty
                           || (x.EmployeeCode != 0 && x.Date.HasValue))
                .WithMessage("Either Id or EmployeeCode with Date must be provided.");
            RuleFor(x => x.EmployeeId)
                .NotEmpty().WithMessage("EmployeeId must not be empty.");
        }
    }
}
