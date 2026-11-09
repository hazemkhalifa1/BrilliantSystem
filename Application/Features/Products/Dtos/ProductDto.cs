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
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public Guid BrandId { get; set; }
        public Guid? CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal Stock { get; set; }
        public List<ProductAdditionalItemDto> AdditionalItems { get; set; } = new();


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
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.Name : string.Empty,
                ProductType = p.ProductType.ToString(),
                PurchasePrice = p.PurchasePrice,
                SellingPrice = p.SellingPrice,
                Stock = p.ProductWarehouses.Sum(pw => pw.Stock),
                AdditionalItems = p.AdditionalItems
                    .Select(a => new ProductAdditionalItemDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        InternalCode = a.InternalCode,
                        SellingPrice = a.SellingPrice
                    })
                    .ToList()
            };

        public static ProductDto FromEntity(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                ExternalCode = product.ExternalCode,
                InternalCode = product.InternalCode,
                BrandName = product.Brand != null ? product.Brand.Name : string.Empty,
                BrandId = product.BrandId,
                CategoryId = product.CategoryId,
                CategoryName = product.Category != null ? product.Category.Name : string.Empty,
                ProductType = product.ProductType.ToString(),
                PurchasePrice = product.PurchasePrice,
                SellingPrice = product.SellingPrice,
                Stock = product.ProductWarehouses.Sum(pw => pw.Stock),
                AdditionalItems = product.AdditionalItems
                    .Select(a => new ProductAdditionalItemDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        InternalCode = a.InternalCode,
                        SellingPrice = a.SellingPrice
                    })
                    .ToList()
            };
        }
    }
}
