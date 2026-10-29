using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    public class SheetOfferAreaDto
    {
        public string AreaName { get; set; } = string.Empty;
        public bool PageBreakBefore { get; set; }
        public List<SheetOfferAreaItemDto> SheetOfferAreaItemDtos { get; set; } = new List<SheetOfferAreaItemDto>();

        public static Expression<Func<SheetOfferArea, SheetOfferAreaDto>> ToDto =>
            a => new SheetOfferAreaDto
            {
                AreaName = a.AreaName,
                PageBreakBefore = a.PageBreakBefore,
                SheetOfferAreaItemDtos = a.SheetOfferAreaItems.Select(i => new SheetOfferAreaItemDto
                {
                    Code = i.Code,
                    Description = i.Description,
                    Supply = i.Supply,
                    WithIsolationsAndInstallations = i.WithIsolationsAndInstallations,
                    PageBreakBefore = i.PageBreakBefore,
                    ProductId = i.ProductId,
                    ProductName = i.Product != null ? i.Product.Name : string.Empty,
                    ProductDescription = i.Product != null ? i.Product.Description : string.Empty,
                    Quantity = i.Quantity,
                    Price = i.Price,
                    Units = i.Units,
                    TotalPrice = i.TotalPrice
                }).ToList()
            };
    }
}
