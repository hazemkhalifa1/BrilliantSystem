using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.ProductCategories.DTOs;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductCategories.Queries.GetProductCategoryById
{
    public class GetProductCategoryByIdQueryHandler : IQueryHandler<GetProductCategoryByIdQuery, ProductCategoryDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetProductCategoryByIdQueryHandler> _logger;

        public GetProductCategoryByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetProductCategoryByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ProductCategoryDto> Handle(GetProductCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Repository<ProductCategory>()
                .Query(c => c.Id == request.Id)
                .Select(ProductCategoryDto.FromEntity)
                .FirstOrDefaultAsync(cancellationToken);

            if (category == null)
            {
                _logger.LogError("Product category with Id {Id} not found.", request.Id);
                throw new NotFoundException($"Product category with Id {request.Id} not found.");
            }

            return category;
        }
    }
}
