using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Application.Features.Warehouses.Commands;

public sealed class CreateWarehouseCommandHandler : ICommandHandler<CreateWarehouseCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateWarehouseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<bool> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = new Warehouse
        {
            Name = request.Name,
            Location = request.Location,
            ProductWarehouses = request.productWarehouses?.Select(pw => new ProductWarehouse
            {
                ProductId = pw.ProductId,
                Stock = pw.Stock
            }).ToList() ?? new List<ProductWarehouse>()
        };

        await _unitOfWork.Repository<Warehouse>().AddAsync(warehouse, cancellationToken);
        var result = await _unitOfWork.CompleteAsync(cancellationToken);

        if (result <= 0)
        {
            throw new Exception("Failed to create warehouse.");
        }

        return true;
    }
}
