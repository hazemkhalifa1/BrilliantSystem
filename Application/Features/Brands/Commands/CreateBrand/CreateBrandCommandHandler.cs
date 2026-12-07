using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Brands.Commands.CreateBrand
{
    public class CreateBrandCommandHandler : ICommandHandler<CreateBrandCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateBrandCommandHandler> _logger;

        public CreateBrandCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateBrandCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
        {
            if (!(await _unitOfWork.Repository<Sector>().ExistsAsync(s => s.Id == request.SectorId)))
            {
                _logger.LogError($"Sector with ID {request.SectorId} not found");
                throw new NotFoundException("Sector", request.SectorId);
            }
            var brand = new Brand() { Name = request.Name, SectorId = request.SectorId };
            await _unitOfWork.Repository<Brand>().AddAsync(brand);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to create brand");
                throw new Exception("Failed to create brand");
            }
            return true;
        }
    }
}
