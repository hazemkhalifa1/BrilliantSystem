using FluentValidation;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Commands.DeleteProductWarehouse
{
    public class DeleteProductWarehouseCommandValidation : AbstractValidator<DeleteProductWarehouseCommand>
    {
        public DeleteProductWarehouseCommandValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");
        }
    }
}
