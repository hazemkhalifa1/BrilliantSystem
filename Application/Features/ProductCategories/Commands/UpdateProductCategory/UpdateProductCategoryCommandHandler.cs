using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.UpdateProductCategory
{
    public class UpdateProductCategoryCommandHandler : ICommandHandler<UpdateProductCategoryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateProductCategoryCommandHandler> _logger;

        public UpdateProductCategoryCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateProductCategoryCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateProductCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Repository<ProductCategory>()
                .Query(c => c.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException($"Product category with Id {request.Id} not found.");

            var brand = await _unitOfWork.Repository<Brand>()
                .Query(b => b.Id == request.BrandId)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException($"Brand with Id {request.BrandId} not found.");

            if (await _unitOfWork.Repository<ProductCategory>().ExistsAsync(
                    c => c.Name == request.Name && c.BrandId == request.BrandId && c.Id != request.Id && c.ParentCategoryId == request.ParentCategoryId, cancellationToken))
            {
                throw new ConflictException($"Category '{request.Name}' already exists for this brand.");
            }

            if (category.Name != request.Name)
                category.Name = request.Name;

            if (category.BrandId != request.BrandId)
                category.BrandId = request.BrandId;

            if (category.ParentCategoryId != request.ParentCategoryId)
            {
                if (request.ParentCategoryId.HasValue)
                {
                    if (request.ParentCategoryId.Value == request.Id)
                        throw new ConflictException("A category cannot be its own parent.");

                    var parent = await _unitOfWork.Repository<ProductCategory>()
                        .Query(c => c.Id == request.ParentCategoryId.Value)
                        .FirstOrDefaultAsync(cancellationToken)
                        ?? throw new NotFoundException($"Parent category with Id {request.ParentCategoryId} not found.");

                    if (parent.BrandId != request.BrandId)
                        throw new ConflictException("Parent category must belong to the same brand.");

                    // cycle guard: the new parent must not be a descendant of this category
                    var ancestors = await _unitOfWork.Repository<ProductCategory>()
                        .Query()
                        .Where(c => c.BrandId == request.BrandId)
                        .Select(c => new { c.Id, c.ParentCategoryId })
                        .ToListAsync(cancellationToken);
                    var byId = ancestors.ToDictionary(a => a.Id, a => a.ParentCategoryId);
                    var cursor = request.ParentCategoryId;
                    while (cursor.HasValue && byId.TryGetValue(cursor.Value, out var next))
                    {
                        if (next == request.Id)
                            throw new ConflictException("Cannot move a category under one of its own children.");
                        cursor = next;
                    }
                }

                category.ParentCategoryId = request.ParentCategoryId;
            }

            _unitOfWork.Repository<ProductCategory>().Update(category);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to update product category.");
                return false;
            }

            return true;
        }
    }
}
