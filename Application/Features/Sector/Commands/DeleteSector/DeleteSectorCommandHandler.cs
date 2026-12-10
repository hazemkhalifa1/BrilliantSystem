using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Sectors.Commands.DeleteSector;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.DeleteSector
{
    public class DeleteSectorCommandHandler : ICommandHandler<DeleteSectorCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteSectorCommandHandler> _logger;

        public DeleteSectorCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteSectorCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteSectorCommand request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Repository<Sector>()
                .Query(c => c.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException($"Sector with Id {request.Id} not found.");

            if (await _unitOfWork.Repository<ProductCategory>().ExistsAsync(
                    c => c.Sectors.Any(s => s.Id == request.Id), cancellationToken))
            {
                throw new ConflictException($"Sector '{category.Name}' still has categories. Remove or reassign them first.");
            }

            if (await _unitOfWork.Repository<Sector>().ExistsAsync(
                    c => c.ParentSectorId == request.Id, cancellationToken))
            {
                throw new ConflictException($"Sector '{category.Name}' still has sub-sectors. Remove or reassign them first.");
            }

            _unitOfWork.Repository<Sector>().Delete(category);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            return result > 0;
        }
    }
}
