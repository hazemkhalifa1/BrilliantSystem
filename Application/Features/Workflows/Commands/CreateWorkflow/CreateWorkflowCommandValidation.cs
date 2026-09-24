using BrilliantSystem.Domain.Enums;
using FluentValidation;

namespace BrilliantSystem.Application.Features.Workflows.Commands.CreateWorkflow
{
    public class CreateWorkflowCommandValidation : AbstractValidator<CreateWorkflowCommand>
    {
        public CreateWorkflowCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
            RuleFor(x => x.RequestType)
                .IsInEnum().WithMessage("RequestType is required.");
            RuleFor(x => x.WorkflowStepCommands)
                .NotEmpty().WithMessage("WorkflowStepCommands is required.")
                .WithMessage("WorkflowStepCommands must contain at least one step.");
        }
    }

    public class CreateWorkflowStepCommandValidation : AbstractValidator<CreateWorkflowStepCommand>
    {
        public CreateWorkflowStepCommandValidation()
        {
            RuleFor(x => x.Order)
                .GreaterThan(0).WithMessage("Order must be greater than 0.");
            RuleFor(x => x.TargetType)
                .IsInEnum().WithMessage("TargetType is required.");
            RuleFor(x => x.RoleId)
                .NotEmpty().When(x => x.TargetType == ApprovalTargetType.Role).WithMessage("RoleId is required when TargetType is Role.");
            RuleFor(x => x.DepartmentId)
                .NotEmpty().When(x => x.TargetType == ApprovalTargetType.Department).WithMessage("DepartmentId is required when TargetType is Department.");
            RuleFor(x => x.UserId)
                .NotEmpty().When(x => x.TargetType == ApprovalTargetType.User).WithMessage("UserId is required when TargetType is User.");
        }
    }
}
