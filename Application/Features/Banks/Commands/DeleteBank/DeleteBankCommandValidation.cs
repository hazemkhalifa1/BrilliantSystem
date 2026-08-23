using FluentValidation;

namespace BrilliantSystem.Application.Features.Banks.Commands.DeleteBank
{
    public class DeleteBankCommandValidation : AbstractValidator<DeleteBankCommand>
    {
        public DeleteBankCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Bank Id is required.");
        }
    }
}