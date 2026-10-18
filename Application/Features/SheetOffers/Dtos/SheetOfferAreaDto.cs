using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    public class SheetOfferAreaDto
    {
        public string AreaName { get; set; } = string.Empty;
        public string Supply { get; set; } = string.Empty;
        public bool WithIsolationsAndInstallations { get; set; }
        public List<SheetOfferAreaItemDto> SheetOfferAreaItemDtos { get; set; } = new List<SheetOfferAreaItemDto>();

        public static Expression<Func<SheetOfferArea, SheetOfferAreaDto>> ToDto =>
            a => new SheetOfferAreaDto
            {
                AreaName = a.AreaName,
                Supply = a.Supply,
                WithIsolationsAndInstallations = a.WithIsolationsAndInstallations,
                SheetOfferAreaItemDtos = a.SheetOfferAreaItems.Select(i => new SheetOfferAreaItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    Price = i.Price,
                    Units = i.Units,
                    TotalPrice = i.TotalPrice
                }).ToList()
            };
    }
}
