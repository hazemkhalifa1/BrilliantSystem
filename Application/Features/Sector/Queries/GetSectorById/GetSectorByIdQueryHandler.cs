using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Sectors.DTOs;
using BrilliantSystem.Application.Features.Sectors.Queries.GetSectorById;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductCategories.Queries.GetSectorById
{
    public class GetSectorByIdQueryHandler : IQueryHandler<GetSectorByIdQuery, SectorDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetSectorByIdQueryHandler> _logger;

        public GetSectorByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetSectorByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<SectorDto> Handle(GetSectorByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Repository<Sector>()
                .Query(c => c.Id == request.Id)
                .Select(SectorDto.FromEntity)
                .FirstOrDefaultAsync(cancellationToken);

            if (category == null)
            {
                _logger.LogError("Sector with Id {Id} not found.", request.Id);
                throw new NotFoundException($"Sector with Id {request.Id} not found.");
            }

            return category;
        }
    }
}
