using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    public class SheetOfferAreaItemDto
    {
        /// <summary>"1", "1.1", "1.2", "2" ...</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>Free-text description for sub items (no product).</summary>
        public string Description { get; set; } = string.Empty;
        public Guid? ProductId { get; set; }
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
                Code = i.Code,
                Description = i.Description,
                ProductId = i.ProductId,
                ProductName = i.Product != null ? i.Product.Name : string.Empty,
                ProductDescription = i.Product != null ? i.Product.Description : string.Empty,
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
