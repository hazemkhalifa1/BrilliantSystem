using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SheetOffers.Queries.GetSheetOfferById
{
    public class GetSheetOfferByIdQueryHandler : IQueryHandler<GetSheetOfferByIdQuery, SheetOfferDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetSheetOfferByIdQueryHandler> _logger;

        public GetSheetOfferByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetSheetOfferByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<SheetOfferDto> Handle(GetSheetOfferByIdQuery request, CancellationToken cancellationToken)
        {
            var sheetOffer = await _unitOfWork.Repository<SheetOffer>()
                .Query(s => s.Id == request.Id)
                .AsNoTracking()
                .Select(SheetOfferDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (sheetOffer == null)
            {
                _logger.LogWarning("SheetOffer with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("SheetOffer Not Found");
            }

            return sheetOffer;
        }
    }
}
