using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    public class SheetOfferAreaItemDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductDescription { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public string Supply { get; set; } = string.Empty;
        public bool WithIsolationsAndInstallations { get; set; }
        public bool PageBreakBefore { get; set; }
        public string Units { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }

        public static Expression<Func<SheetOfferAreaItem, SheetOfferAreaItemDto>> ToDto =>
            i => new SheetOfferAreaItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                ProductDescription = i.Product.Description,
                Quantity = i.Quantity,
                Price = i.Price,
                Supply = i.Supply,
                WithIsolationsAndInstallations = i.WithIsolationsAndInstallations,
                PageBreakBefore = i.PageBreakBefore,
                Units = i.Units,
                TotalPrice = i.TotalPrice
            };
    }
}
