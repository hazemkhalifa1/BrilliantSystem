using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Products.Dtos
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ExternalCode { get; set; } = string.Empty;
        public string ProductType { get; set; } = string.Empty;
        public string InternalCode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public Guid BrandId { get; set; }
        public decimal Stock { get; set; }


        public static Expression<Func<Product, ProductDto>> MapToResponse =>
            p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                ExternalCode = p.ExternalCode,
                InternalCode = p.InternalCode,
                BrandName = p.Brand != null ? p.Brand.Name : string.Empty,
                BrandId = p.BrandId,
                ProductType = p.ProductType.ToString(),
                Price = p.Price,
                Stock = p.ProductWarehouses.Sum(pw => pw.Stock)
            };
    }
}
