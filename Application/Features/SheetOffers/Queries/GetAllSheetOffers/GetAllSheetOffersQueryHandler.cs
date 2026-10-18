using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SheetOffers.Queries.GetAllSheetOffers
{
    public class GetAllSheetOffersQueryHandler : IQueryHandler<GetAllSheetOffersQuery, PagedResult<SheetOfferDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllSheetOffersQueryHandler> _logger;

        public GetAllSheetOffersQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllSheetOffersQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<SheetOfferDto>> Handle(GetAllSheetOffersQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<SheetOffer>()
                .Query(s => s.Project.Customer.Name.Contains(request.Search ?? string.Empty)
                         || s.Entity.Contains(request.Search ?? string.Empty)
                         || s.Code.Contains(request.Search ?? string.Empty))
                .AsNoTracking();

            var totalCount = await query.CountAsync(cancellationToken);

            var sheetOffers = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(SheetOfferDto.ToDto)
                .ToListAsync(cancellationToken);

            return new PagedResult<SheetOfferDto>
            {
                Items = sheetOffers,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
