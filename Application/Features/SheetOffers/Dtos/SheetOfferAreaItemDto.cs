using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    public class SheetOfferAreaItemDto
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public string Units { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }

        public static Expression<Func<SheetOfferAreaItem, SheetOfferAreaItemDto>> ToDto =>
            i => new SheetOfferAreaItemDto
            {
                ProductName = i.Product.Name,
                Quantity = i.Quantity,
                Price = i.Price,
                Units = i.Units,
                TotalPrice = i.TotalPrice
            };
    }
}
