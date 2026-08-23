using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Brands.DTOs;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Brands.Commands.CreateBrand
{
    public class CreateBrandCommandHandler : ICommandHandler<CreateBrandCommand, BrandDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateBrandCommandHandler> _logger;

        public CreateBrandCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateBrandCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<BrandDto> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
        {
            var brand = new Brand() { Name = request.Name };
            await _unitOfWork.Repository<Brand>().AddAsync(brand);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to create brand");
                throw new Exception("Failed to create brand");
            }
            var Dto = BrandDto.FromEntity.Compile()(brand);
            return Dto;
        }
    }
}
