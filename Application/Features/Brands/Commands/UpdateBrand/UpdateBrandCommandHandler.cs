using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Brands.DTOs;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Brands.Commands.UpdateBrand
{
    public class UpdateBrandCommandHandler : ICommandHandler<UpdateBrandCommand, BrandDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateBrandCommandHandler> _logger;


        public UpdateBrandCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateBrandCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<BrandDto> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
        {
            var brand = await _unitOfWork.Repository<Brand>().Query(b => b.Id == request.Id).FirstOrDefaultAsync();
            if (brand == null)
            {
                _logger.LogError("Brand with Id {request.Id} not found.", request.Id);
                throw new Exception($"Brand with Id {request.Id} not found.");
            }

            if (brand.Name != request.Name)
                brand.Name = request.Name;

            _unitOfWork.Repository<Brand>().Update(brand);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to update the brand.");
                throw new Exception("Failed to update the brand.");
            }

            var Dto = BrandDto.FromEntity.Compile()(brand);

            return Dto;
        }
    }
}
