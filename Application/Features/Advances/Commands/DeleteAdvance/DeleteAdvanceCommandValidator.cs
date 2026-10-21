/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using FluentValidation;

namespace BrilliantSystem.Application.Features.Advances.Commands.DeleteAdvance
{
    public class DeleteAdvanceCommandValidator : AbstractValidator<DeleteAdvanceCommand>
    {
        public DeleteAdvanceCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}

