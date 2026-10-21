/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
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

