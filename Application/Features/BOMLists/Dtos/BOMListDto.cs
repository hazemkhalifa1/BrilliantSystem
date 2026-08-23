using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.BOMLists.Dtos
{
    public class BOMListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string FinalProductName { get; set; } = string.Empty;
        public List<BOMListItemDto> BOMListItemDtos { get; set; } = new List<BOMListItemDto>();

        public static Expression<Func<BOMList, BOMListDto>> ToDto =>

            b => new BOMListDto
            {
                Id = b.Id,
                Name = b.Name,
                FinalProductName = b.FinalProduct != null ? b.FinalProduct.Name : string.Empty,
                BOMListItemDtos = b.BOMListItems.Select(i => new BOMListItemDto
                {
                    ComponentProductName = i.ComponentProduct != null ? i.ComponentProduct.Name : string.Empty,
                    Quantity = i.Quantity
                }).ToList()
            };

    }
}
