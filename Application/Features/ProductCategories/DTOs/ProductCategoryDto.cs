using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.ProductCategories.DTOs
{
    public class ProductCategorySectorDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ProductCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public List<ProductCategorySectorDto> Sectors { get; set; } = new();
        public Guid? ParentCategoryId { get; set; }

        public static Expression<Func<ProductCategory, ProductCategoryDto>> FromEntity =>
            c => new ProductCategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                BrandId = c.BrandId,
                BrandName = c.Brand.Name,
                Sectors = c.Sectors
                    .OrderBy(s => s.Name)
                    .Select(s => new ProductCategorySectorDto
                    {
                        Id = s.Id,
                        Name = s.Name
                    })
                    .ToList(),
                ParentCategoryId = c.ParentCategoryId
            };
    }
}
