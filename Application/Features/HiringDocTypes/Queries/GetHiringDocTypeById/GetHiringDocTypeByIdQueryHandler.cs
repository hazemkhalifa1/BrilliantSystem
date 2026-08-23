using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.HiringDocTypes.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Queries.GetHiringDocTypeById
{
    public class GetHiringDocTypeByIdQueryHandler : IQueryHandler<GetHiringDocTypeByIdQuery, HiringDocTypeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetHiringDocTypeByIdQueryHandler> _logger;

        public GetHiringDocTypeByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetHiringDocTypeByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<HiringDocTypeDto> Handle(GetHiringDocTypeByIdQuery request, CancellationToken cancellationToken)
        {
            var hiringDocType = await _unitOfWork.Repository<HiringDocType>()
                .Query(h => h.Id == request.Id)
                .AsNoTracking()
                .Include(h => h.HiringDocs)
                .Select(HiringDocTypeDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (hiringDocType == null)
            {
                _logger.LogWarning("HiringDocType with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("HiringDocType Not Found");
            }

            return hiringDocType;
        }
    }
}
