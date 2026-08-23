using FluentValidation;

namespace BrilliantSystem.Application.Features.BOMLists.Commands.DeleteBOMList
{
    public class DeleteBOMListCommandValidation : AbstractValidator<DeleteBOMListCommand>
    {
        public DeleteBOMListCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
