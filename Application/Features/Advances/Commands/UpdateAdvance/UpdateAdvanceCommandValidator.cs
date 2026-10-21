/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using FluentValidation;

namespace BrilliantSystem.Application.Features.Advances.Commands.UpdateAdvance
{
    public class UpdateAdvanceCommandValidator : AbstractValidator<UpdateAdvanceCommand>
    {
        public UpdateAdvanceCommandValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0);

            RuleFor(x => x.EmployeeName).NotEmpty();

            RuleFor(x => x.Description).NotEmpty();
        }
    }
}

