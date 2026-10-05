using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Dtos;

namespace BrilliantSystem.Application.Features.Products.Queries.GetProductCardById
{
    public record GetProductCardByIdQuery : IQuery<ProductCardDto>
    {
        public Guid Id { get; set; }
        public bool CanViewPrice { get; set; }
    }
}
