using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.CreateProductCategory
{
    public class CreateProductCategoryCommandHandler : ICommandHandler<CreateProductCategoryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateProductCategoryCommandHandler> _logger;

        public CreateProductCategoryCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateProductCategoryCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateProductCategoryCommand request, CancellationToken cancellationToken)
        {
            var brand = await _unitOfWork.Repository<Brand>()
                .GetByIdAsync(request.BrandId, cancellationToken)
                ?? throw new NotFoundException($"Brand with Id {request.BrandId} not found.");

            var requestedSectorIds = (request.SectorIds ?? new List<Guid>())
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList();

            var sectors = requestedSectorIds.Count == 0
                ? new List<Sector>()
                : await _unitOfWork.Repository<Sector>()
                    .Query(s => requestedSectorIds.Contains(s.Id))
                    .ToListAsync(cancellationToken);

            if (sectors.Count != requestedSectorIds.Count)
            {
                var foundIds = sectors.Select(s => s.Id).ToHashSet();
                var missingId = requestedSectorIds.First(id => !foundIds.Contains(id));
                throw new NotFoundException("Sector", missingId);
            }

            if (request.ParentCategoryId.HasValue)
            {
                var parent = await _unitOfWork.Repository<ProductCategory>()
                    .Query(c => c.Id == request.ParentCategoryId.Value)
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? throw new NotFoundException($"Parent category with Id {request.ParentCategoryId} not found.");

                if (parent.BrandId != request.BrandId)
                    throw new ConflictException("Parent category must belong to the same brand.");
            }

            if (await _unitOfWork.Repository<ProductCategory>().ExistsAsync(
                    c => c.Name == request.Name && c.BrandId == request.BrandId && c.ParentCategoryId == request.ParentCategoryId, cancellationToken))
            {
                throw new ConflictException($"Category '{request.Name}' already exists for this brand.");
            }

            var category = new ProductCategory
            {
                Name = request.Name,
                Sectors = sectors,
                BrandId = request.BrandId,
                ParentCategoryId = request.ParentCategoryId
            };

            await _unitOfWork.Repository<ProductCategory>().AddAsync(category);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to create product category");
                return false;
            }

            return true;
        }
    }
}
