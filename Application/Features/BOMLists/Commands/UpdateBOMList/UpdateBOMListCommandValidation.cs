using FluentValidation;

namespace BrilliantSystem.Application.Features.BOMLists.Commands.UpdateBOMList
{
    public class UpdateBOMListCommandValidation : AbstractValidator<UpdateBOMListCommand>
    {
        public UpdateBOMListCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.BOMListItems).NotEmpty();
        }
    }
}
