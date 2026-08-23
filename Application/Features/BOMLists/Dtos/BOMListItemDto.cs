using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.BOMLists.Dtos
{
    public class BOMListItemDto
    {
        public string ComponentProductName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public static Func<BOMListItem, BOMListItemDto> ToDto =>
        i => new BOMListItemDto
        {
            ComponentProductName = i.ComponentProduct.Name,
            Quantity = i.Quantity
        };

    }
}