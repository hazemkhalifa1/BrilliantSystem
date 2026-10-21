/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using FluentValidation;

namespace BrilliantSystem.Application.Features.Advances.Commands.CompleteAdvance
{
    public class CompleteAdvanceCommandValidator : AbstractValidator<CompleteAdvanceCommand>
    {
        public CompleteAdvanceCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}

