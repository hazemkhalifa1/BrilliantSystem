using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.HiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocs.Queries.GetHiringDocById
{
    public class GetHiringDocByIdQueryHandler : IQueryHandler<GetHiringDocByIdQuery, HiringDocDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetHiringDocByIdQueryHandler> _logger;

        public GetHiringDocByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetHiringDocByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<HiringDocDto> Handle(GetHiringDocByIdQuery request, CancellationToken cancellationToken)
        {
            var hiringDoc = _unitOfWork.Repository<HiringDoc>()
                .Query(h => h.Id == request.Id)
                .AsNoTracking()
                .Select(HiringDocDto.ToDto)
                .FirstOrDefault();

            if (hiringDoc == null)
            {
                _logger.LogWarning("HiringDoc with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("HiringDoc Not Found");
            }

            return hiringDoc;
        }
    }
}
