using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Sectors.Commands.UpdateSector;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.UpdateSector
{
    public class UpdateSectorCommandHandler : ICommandHandler<UpdateSectorCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateSectorCommandHandler> _logger;

        public UpdateSectorCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateSectorCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateSectorCommand request, CancellationToken cancellationToken)
        {
            var sector = await _unitOfWork.Repository<Sector>()
                .Query(c => c.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException($"Sector with Id {request.Id} not found.");


            if (await _unitOfWork.Repository<Sector>().ExistsAsync(
                    c => c.Name == request.Name && c.Id != request.Id && c.ParentSectorId == request.ParentSectorId, cancellationToken))
            {
                throw new ConflictException($"Sector '{request.Name}' already exists");
            }

            if (sector.Name != request.Name)
                sector.Name = request.Name;


            if (sector.ParentSectorId != request.ParentSectorId)
            {
                if (request.ParentSectorId.HasValue)
                {
                    if (request.ParentSectorId.Value == request.Id)
                        throw new ConflictException("A sector cannot be its own parent.");

                    var parent = await _unitOfWork.Repository<Sector>()
                        .Query(c => c.Id == request.ParentSectorId.Value)
                        .FirstOrDefaultAsync(cancellationToken)
                        ?? throw new NotFoundException($"Parent sector with Id {request.ParentSectorId} not found.");

                    // cycle guard: the new parent must not be a descendant of this sector
                    var ancestors = await _unitOfWork.Repository<Sector>()
                        .Query()
                        .Select(c => new { c.Id, c.ParentSectorId })
                        .ToListAsync(cancellationToken);
                    var byId = ancestors.ToDictionary(a => a.Id, a => a.ParentSectorId);
                    var cursor = request.ParentSectorId;
                    while (cursor.HasValue && byId.TryGetValue(cursor.Value, out var next))
                    {
                        if (next == request.Id)
                            throw new ConflictException("Cannot move a sector under one of its own children.");
                        cursor = next;
                    }
                }

                sector.ParentSectorId = request.ParentSectorId;
            }

            _unitOfWork.Repository<Sector>().Update(sector);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to update sector.");
                return false;
            }

            return true;
        }
    }
}
