using FluentValidation;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Commands.UpdateProductWarehouse
{
    public class UpdateProductWarehouseCommandValidation : AbstractValidator<UpdateProductWarehouseCommand>
    {
        public UpdateProductWarehouseCommandValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("ProductId is required.");
            RuleFor(x => x.WarehouseId)
                .NotEmpty().WithMessage("WarehouseId is required.");
            RuleFor(x => x.Stock)
                .NotEmpty().WithMessage("Stock is required.");
        }
    }
}
