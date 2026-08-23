using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SheetOffers.Queries.GetAllSheetOffers
{
    public class GetAllSheetOffersQueryHandler : IQueryHandler<GetAllSheetOffersQuery, List<SheetOfferDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllSheetOffersQueryHandler> _logger;

        public GetAllSheetOffersQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllSheetOffersQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<SheetOfferDto>> Handle(GetAllSheetOffersQuery request, CancellationToken cancellationToken)
        {
            var sheetOffers = await _unitOfWork.Repository<SheetOffer>()
                .Query(s => s.Customer.Name.Contains(request.Search ?? string.Empty)
                         || s.Entity.Contains(request.Search ?? string.Empty)
                         || s.Code.Contains(request.Search ?? string.Empty))
                .AsNoTracking()
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(SheetOfferDto.ToDto)
                .ToListAsync(cancellationToken);

            return sheetOffers;
        }
    }
}
