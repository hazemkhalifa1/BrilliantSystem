using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Dtos;

namespace BrilliantSystem.Application.Features.Products.Queries.GetProductNames
{
    public record GetProductNamesQuery : IQuery<List<ProductNameDto>>;
}
