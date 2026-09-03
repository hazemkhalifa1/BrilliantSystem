using FluentValidation;

namespace BrilliantSystem.Application.Features.Cashs.Commands.UpdateCash
{
    public class UpdateCashCommandValidation : AbstractValidator<UpdateCashCommand>
    {
        public UpdateCashCommandValidation()
        {
            RuleFor(c => c.Id).NotEmpty();
            RuleFor(c => c.Name).NotEmpty();
            RuleFor(c => c.Balance).Equal(c => c.MonetaryCategories.Sum(m => m.Balance * m.Category));
        }
    }
}
