using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Products.Commands;

public sealed class UpdateProductCommandHandler : ICommandHandler<UpdateProductCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Repository<Product>()
                .Query(p => p.Id == request.Id)
                .Include(p => p.AdditionalItems)
                .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        if (await _unitOfWork.Repository<Product>().ExistsAsync(
                p => p.ExternalCode == request.ExternalCode && p.Id != request.Id, cancellationToken))
        {
            throw new ConflictException($"A product with external code '{request.ExternalCode}' already exists.");
        }

        if (await _unitOfWork.Repository<Product>().ExistsAsync(
                p => p.InternalCode == request.InternalCode && p.Id != request.Id, cancellationToken))
        {
            throw new ConflictException($"A product with internal code '{request.InternalCode}' already exists.");
        }

        if (request.ProductWarehouseDtos != null)
        {
            var existingWarehouses = await _unitOfWork.Repository<ProductWarehouse>()
                .Query(pw => pw.ProductId == request.Id)
                .ToListAsync(cancellationToken);

            // Delete removed ones
            var toDelete = existingWarehouses
                .Where(pw => !request.ProductWarehouseDtos.Any(dto => dto.WarehouseId == pw.WarehouseId))
                .ToList();

            foreach (var productWarehouse in toDelete)
                _unitOfWork.Repository<ProductWarehouse>().Delete(productWarehouse);

            foreach (var dto in request.ProductWarehouseDtos)
            {
                var existing = existingWarehouses.FirstOrDefault(pw => pw.WarehouseId == dto.WarehouseId);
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
                        ProductId = request.Id,
                        WarehouseId = dto.WarehouseId,
                        Stock = dto.Stock
                    }, cancellationToken);
                }
            }
        }

        if (request.AdditionalItemIds != null)
        {
            // Replace-style sync: keep exactly the ids the request lists.
            var wantedIds = request.AdditionalItemIds
                .Where(id => id != Guid.Empty && id != request.Id)
                .Distinct()
                .ToHashSet();

            var toRemove = product.AdditionalItems
                .Where(a => !wantedIds.Contains(a.Id))
                .ToList();
            foreach (var item in toRemove)
                product.AdditionalItems.Remove(item);

            var missingIds = wantedIds
                .Where(id => product.AdditionalItems.All(a => a.Id != id))
                .ToList();
            if (missingIds.Count > 0)
            {
                var found = await _unitOfWork.Repository<Product>()
                    .Query(p => missingIds.Contains(p.Id))
                    .ToListAsync(cancellationToken);
                foreach (var item in found)
                    product.AdditionalItems.Add(item);
            }
        }

        if (product.Name != request.Name) product.Name = request.Name;
        if (product.Description != request.Description) product.Description = request.Description;
        if (product.ExternalCode != request.ExternalCode) product.ExternalCode = request.ExternalCode;
        if (product.InternalCode != request.InternalCode) product.InternalCode = request.InternalCode;
        if (!request.PreservePrice && product.PurchasePrice != request.PurchasePrice) product.PurchasePrice = request.PurchasePrice;
        if (!request.PreservePrice && product.SellingPrice != request.SellingPrice) product.SellingPrice = request.SellingPrice;
        if (product.BrandId != request.BrandId) product.BrandId = request.BrandId;
        if (product.CategoryId != request.CategoryId) product.CategoryId = request.CategoryId;
        if (!Equals(product.ProductType.ToString(), request.ProductType)) product.ProductType = Enum.Parse<ProductType>(request.ProductType);

        _unitOfWork.Repository<Product>().Update(product);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return true;
    }
}
