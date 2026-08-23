using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Warehouses.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Warehouses.Commands;

public sealed class UpdateWarehouseCommandHandler : ICommandHandler<UpdateWarehouseCommand, WarehouseDetailsDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateWarehouseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<WarehouseDetailsDto> Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _unitOfWork.Repository<Warehouse>()
                .Query(w => w.Id == request.Id)
                .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Warehouse), request.Id);

        warehouse.Name = request.Name;
        warehouse.Location = request.Location;

        if (request.ProductWarehouseDtos != null)
        {
            var existingWarehouses = await _unitOfWork.Repository<ProductWarehouse>()
                .Query(pw => pw.ProductId == request.Id)
                .ToListAsync(cancellationToken);

            // Delete removed ones
            var toDelete = existingWarehouses
                .Where(pw => !request.ProductWarehouseDtos.Any(dto => dto.ProductId == pw.ProductId))
                .ToList();

            foreach (var productWarehouse in toDelete)
                _unitOfWork.Repository<ProductWarehouse>().Delete(productWarehouse);

            foreach (var dto in request.ProductWarehouseDtos)
            {
                var existing = existingWarehouses.FirstOrDefault(pw => pw.ProductId == dto.ProductId);
                if (existing != null)
                {
                    // Update existing
                    existing.Stock = dto.Stock;
                }
                else
                {
                    // Add new
                    await _unitOfWork.Repository<ProductWarehouse>().AddAsync(new ProductWarehouse
                    {
                        WarehouseId = request.Id,
                        ProductId = dto.ProductId,
                        Stock = dto.Stock
                    }, cancellationToken);
                }
            }
        }

        _unitOfWork.Repository<Warehouse>().Update(warehouse);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return WarehouseDetailsDto.MapToResponse.Compile()(warehouse);
    }
}
