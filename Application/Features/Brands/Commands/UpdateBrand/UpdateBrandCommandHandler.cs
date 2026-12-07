using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Brands.Commands.UpdateBrand
{
    public class UpdateBrandCommandHandler : ICommandHandler<UpdateBrandCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateBrandCommandHandler> _logger;


        public UpdateBrandCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateBrandCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
        {
            var brand = await _unitOfWork.Repository<Brand>().Query(b => b.Id == request.Id).FirstOrDefaultAsync();
            if (brand == null)
            {
                _logger.LogError("Brand with Id {request.Id} not found.", request.Id);
                throw new Exception($"Brand with Id {request.Id} not found.");
            }

            if (brand.Name != request.Name)
                brand.Name = request.Name;

            if (request.SectorId == Guid.Empty || await _unitOfWork.Repository<Sector>().ExistsAsync(s => s.Id == request.SectorId))
            {
                _logger.LogError($"Sector with ID {request.SectorId} not found");
                throw new NotFoundException("Sector", request.SectorId);
            }
            else if (brand.SectorId != request.SectorId)
                brand.SectorId = request.SectorId;

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to update the brand.");
                throw new ConflictException("Failed to update the brand.");
            }

            return true;
        }
    }
}
