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
                    c => c.Name == request.Name && c.BrandId == request.BrandId && c.Id != request.Id, cancellationToken))
            {
                throw new ConflictException($"Category '{request.Name}' already exists for this brand.");
            }

            if (category.Name != request.Name)
                category.Name = request.Name;

            if (category.BrandId != request.BrandId)
                category.BrandId = request.BrandId;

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
