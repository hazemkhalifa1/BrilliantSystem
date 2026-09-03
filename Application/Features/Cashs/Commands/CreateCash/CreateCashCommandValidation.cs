using FluentValidation;

namespace BrilliantSystem.Application.Features.Cashs.Commands.CreateCash
{
    public class CreateCashCommandValidation : AbstractValidator<CreateCashCommand>
    {
        public CreateCashCommandValidation()
        {
            RuleFor(c => c.Name).NotEmpty();
            RuleFor(c => c.Balance).Equal(c => c.MonetaryCategories.Sum(m => m.Balance * m.Category));
        }
    }
}
