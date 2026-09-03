using FluentValidation;

namespace BrilliantSystem.Application.Features.Advances.Commands.UpdateAdvance
{
    public class UpdateAdvanceCommandValidator : AbstractValidator<UpdateAdvanceCommand>
    {
        public UpdateAdvanceCommandValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .Equal(x => x.AdvanceMonetaryCategoryDtos.Sum(m => m.Amount * m.Category));

            RuleFor(x => x.EmployeeName).NotEmpty();

            RuleFor(x => x.Description).NotEmpty();

            RuleFor(x => x.AdvanceMonetaryCategoryDtos.Sum(m => m.Amount * m.Category)).Equal(x => (int)x.Amount).GreaterThan(0);
        }
    }
}
