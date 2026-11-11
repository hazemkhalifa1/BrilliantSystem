using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.ProductCategories.DTOs
{
    public class ProductCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public Guid? ParentCategoryId { get; set; }

        public static Expression<Func<ProductCategory, ProductCategoryDto>> FromEntity =>
            c => new ProductCategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                BrandId = c.BrandId,
                BrandName = c.Brand.Name,
                ParentCategoryId = c.ParentCategoryId
            };
    }
}
