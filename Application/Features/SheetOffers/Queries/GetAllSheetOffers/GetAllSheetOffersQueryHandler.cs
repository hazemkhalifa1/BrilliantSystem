using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SheetOffers.Queries.GetAllSheetOffers
{
    public class GetAllSheetOffersQueryHandler
        : IQueryHandler<GetAllSheetOffersQuery, SheetOfferFamilyPageDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllSheetOffersQueryHandler> _logger;

        public GetAllSheetOffersQueryHandler(
            IUnitOfWork unitOfWork,
            ILogger<GetAllSheetOffersQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<SheetOfferFamilyPageDto> Handle(
            GetAllSheetOffersQuery request,
            CancellationToken cancellationToken)
        {
            var search = request.Search?.Trim() ?? string.Empty;

            // Light projection: the list needs the header columns only, not the
            // areas/items of every document.
            var query = _unitOfWork.Repository<SheetOffer>()
                .Query(s => search == string.Empty
                         || s.Project.Customer.Name.Contains(search)
                         || s.Entity.Contains(search)
                         || s.Code.Contains(search))
                .AsNoTracking();

            var offers = await query
                .OrderByDescending(s => s.Date)
                .Select(SheetOfferListItemDto.ToDto)
                .ToListAsync(cancellationToken);

            // Same project = same offer lineage: revisions of one document.
            // Offers without a project fall back to their own code.
            var families = offers
                .GroupBy(o => o.ProjectId != Guid.Empty ? o.ProjectId.ToString() : o.Code)
                .Select(g => new SheetOfferFamilyDto
                {
                    Key = g.Key,
                    ProjectId = g.First().ProjectId,
                    Revisions = g
                        .OrderByDescending(o => SheetOfferCode.RevisionOf(o.Code))
                        .ThenByDescending(o => o.Date)
                        .ThenByDescending(o => o.Code, StringComparer.OrdinalIgnoreCase)
                        .ToList()
                })
                .OrderByDescending(f => f.Revisions[0].Date)
                .ThenByDescending(f => SheetOfferCode.RevisionOf(f.Revisions[0].Code))
                .ThenBy(f => f.Code, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var page = Math.Max(request.Page, 1);
            var pageSize = Math.Max(request.PageSize, 1);

            var items = families
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            _logger.LogDebug(
                "Sheet offers: {Offers} offers in {Families} groups, page {Page}",
                offers.Count, families.Count, page);

            return new SheetOfferFamilyPageDto
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalFamilies = families.Count,
                TotalOffers = offers.Count
            };
        }
    }
}
