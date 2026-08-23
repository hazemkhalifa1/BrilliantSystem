using FluentValidation;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Queries.GatProductWarehousesById
{
    public class GetProductWarehouseByIdQureyValidation : AbstractValidator<GetProductWarehouseByIdQurey>
    {
        public GetProductWarehouseByIdQureyValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
