using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Warehouses.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Application.Features.Warehouses.Commands;

public sealed class CreateWarehouseCommandHandler : ICommandHandler<CreateWarehouseCommand, WarehouseDetailsDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateWarehouseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<WarehouseDetailsDto> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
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
        await _unitOfWork.CompleteAsync(cancellationToken);

        return WarehouseDetailsDto.MapToResponse.Compile()(warehouse);
    }
}
