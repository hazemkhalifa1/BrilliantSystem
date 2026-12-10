using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Brands.DTOs
{
    public class BrandDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public static Expression<Func<Brand, BrandDto>> FromEntity =>

            b => new BrandDto
            {
                Id = b.Id,
                Name = b.Name
            };

    }
}
