using FluentValidation;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.DeleteContractRenew
{
    public class DeleteContractRenewCommandValidation : AbstractValidator<DeleteContractRenewCommand>
    {
        public DeleteContractRenewCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
