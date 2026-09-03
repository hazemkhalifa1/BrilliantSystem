using FluentValidation;

namespace BrilliantSystem.Application.Features.Cashs.Commands.DeleteCash
{
    public class DeleteCashCommandValidation : AbstractValidator<DeleteCashCommand>
    {
        public DeleteCashCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
