using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Brands.DTOs;

namespace BrilliantSystem.Application.Features.Brands.Queries.GetBrandById
{
    public record GetBrandByIdQuery : IQuery<BrandDto>
    {
        public Guid Id { get; set; }
    }
}
