using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Brands.DTOs;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Brands.Queries.GetBrandById
{
    public class GetBrandByIdQueryHandler : IQueryHandler<GetBrandByIdQuery, BrandDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetBrandByIdQueryHandler> _logger;
        public GetBrandByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetBrandByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<BrandDto> Handle(GetBrandByIdQuery request, CancellationToken cancellationToken)
        {
            var brand = await _unitOfWork.Repository<Brand>()
                .Query(b => b.Id == request.Id)
                .Select(BrandDto.FromEntity)
                .FirstOrDefaultAsync(cancellationToken);

            if (brand == null)
            {
                _logger.LogError("Brand with Id {Id} not found.", request.Id);
                throw new NotFoundException($"Brand with Id {request.Id} not found.");
            }

            return brand;
        }
    }
}
