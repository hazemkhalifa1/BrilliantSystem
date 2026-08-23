using FluentValidation;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Commands.CreateProductWarehouse
{
    public class CreateProductWarehouseCommandValidation : AbstractValidator<CreateProductWarehouseCommand>
    {
        public CreateProductWarehouseCommandValidation()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("ProductId is required.");
            RuleFor(x => x.WarehouseId)
                .NotEmpty().WithMessage("WarehouseId is required.");
            RuleFor(x => x.Stock)
                .NotEmpty().WithMessage("Stock is required.");
        }
    }
}
