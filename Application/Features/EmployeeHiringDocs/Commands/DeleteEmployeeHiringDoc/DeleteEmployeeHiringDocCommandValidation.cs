using FluentValidation;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.DeleteEmployeeHiringDoc
{
    public class DeleteEmployeeHiringDocCommandValidation : AbstractValidator<DeleteEmployeeHiringDocCommand>
    {
        public DeleteEmployeeHiringDocCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
