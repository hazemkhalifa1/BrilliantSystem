using FluentValidation;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.CreateContractRenew
{
    public class CreateContractRenewCommandValidation : AbstractValidator<CreateContractRenewCommand>
    {
        public CreateContractRenewCommandValidation()
        {
            RuleFor(x => x.EmployeeId).NotEmpty().WithMessage("EmployeeId is required.");
            RuleFor(x => x.RenewDate).NotEmpty().WithMessage("RenewDate is required.");
        }
    }
}
