using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Sectors.Commands.CreateSector;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.CreateSector
{
    public class CreateSectorCommandHandler : ICommandHandler<CreateSectorCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateSectorCommandHandler> _logger;

        public CreateSectorCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateSectorCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateSectorCommand request, CancellationToken cancellationToken)
        {
            if (request.ParentSectorId.HasValue)
            {
                var parent = await _unitOfWork.Repository<Sector>()
                    .Query(c => c.Id == request.ParentSectorId.Value)
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? throw new NotFoundException($"Parent category with Id {request.ParentSectorId} not found.");
            }

            if (await _unitOfWork.Repository<Sector>().ExistsAsync(
                    c => c.Name == request.Name && c.ParentSectorId == request.ParentSectorId, cancellationToken))
            {
                throw new ConflictException($"Sector '{request.Name}' already exists for this brand.");
            }

            var category = new Sector
            {
                Name = request.Name,
                ParentSectorId = request.ParentSectorId
            };

            await _unitOfWork.Repository<Sector>().AddAsync(category);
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
