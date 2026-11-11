using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.DeleteProductCategory
{
    public class DeleteProductCategoryCommandHandler : ICommandHandler<DeleteProductCategoryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteProductCategoryCommandHandler> _logger;

        public DeleteProductCategoryCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteProductCategoryCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteProductCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Repository<ProductCategory>()
                .Query(c => c.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException($"Product category with Id {request.Id} not found.");

            if (await _unitOfWork.Repository<Product>().ExistsAsync(
                    p => p.CategoryId == request.Id, cancellationToken))
            {
                throw new ConflictException($"Category '{category.Name}' still has products. Remove or reassign them first.");
            }

            if (await _unitOfWork.Repository<ProductCategory>().ExistsAsync(
                    c => c.ParentCategoryId == request.Id, cancellationToken))
            {
                throw new ConflictException($"Category '{category.Name}' still has sub-categories. Remove or reassign them first.");
            }

            _unitOfWork.Repository<ProductCategory>().Delete(category);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            return result > 0;
        }
    }
}
