using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Brands.Commands.DeleteBrand
{
    public class DeleteBrandCommandHandler : ICommandHandler<DeleteBrandCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteBrandCommandHandler> _logger;

        public DeleteBrandCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteBrandCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
        {
            var brand = await _unitOfWork.Repository<Brand>().Query(b => b.Id == request.Id).FirstOrDefaultAsync();
            if (brand == null)
            {
                _logger.LogError("Brand with Id {request.Id} not found.", request.Id);
                throw new Exception($"Brand with Id {request.Id} not found.");
            }

            // Categories of this brand are cascade-deleted; the category→product FK is
            // NO ACTION in the DB, so a category that still owns products would abort
            // the whole delete. Surface it as a clear conflict instead.
            var blockingCategory = await _unitOfWork.Repository<ProductCategory>().Query()
                .Where(c => c.BrandId == request.Id && c.Products.Any())
                .OrderBy(c => c.Name)
                .Select(c => c.Name)
                .FirstOrDefaultAsync(cancellationToken);

            if (blockingCategory != null)
            {
                throw new Exception($"Brand '{brand.Name}' cannot be deleted: category '{blockingCategory}' still has products.");
            }

            _unitOfWork.Repository<Brand>().Delete(brand);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            return result > 0;
        }
    }
}
