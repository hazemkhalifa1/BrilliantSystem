using FluentValidation;

namespace BrilliantSystem.Application.Features.Advances.Commands.CreateAdvance
{
    public class CreateAdvanceCommandValidator : AbstractValidator<CreateAdvanceCommand>
    {
        public CreateAdvanceCommandValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .Equal(x => x.AdvanceMonetaryCategoryDtos.Sum(m => m.Amount * m.Category));

            RuleFor(x => x.EmployeeName).NotEmpty();

            RuleFor(x => x.Description).NotEmpty();

            RuleFor(x => x.AdvanceMonetaryCategoryDtos.Sum(m => m.Amount * m.Category)).GreaterThan(0).Equal(x => (int)x.Amount).NotEmpty();
        }
    }
}
