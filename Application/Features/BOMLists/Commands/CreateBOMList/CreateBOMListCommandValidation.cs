using BrilliantSystem.Application.Features.BOMLists.Dtos;
using FluentValidation;

namespace BrilliantSystem.Application.Features.BOMLists.Commands.CreateBOMList
{
    public class CreateBOMListCommandValidation : AbstractValidator<CreateBOMListCommand>
    {
        public CreateBOMListCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty();

            RuleFor(x => x.BOMListItems)
                .NotEmpty();
        }
    }
    public class CreateBOMListItemsCommandValidation : AbstractValidator<CommandBOMListItems>
    {
        public CreateBOMListItemsCommandValidation()
        {
            RuleFor(x => x.ComponentProductId)
                .NotEmpty();

            RuleFor(x => x.Quantity)
                .NotEmpty()
                .GreaterThan(0);
        }
    }
}
