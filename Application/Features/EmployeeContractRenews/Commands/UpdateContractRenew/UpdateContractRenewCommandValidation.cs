using FluentValidation;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.UpdateContractRenew
{
    public class UpdateContractRenewCommandValidation : AbstractValidator<UpdateContractRenewCommand>
    {
        public UpdateContractRenewCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
            RuleFor(x => x.EmployeeId).NotEmpty().WithMessage("EmployeeId is required.");
            RuleFor(x => x.RenewDate).NotEmpty().WithMessage("RenewDate is required.");
        }
    }
}
