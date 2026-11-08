using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Products.Dtos
{
    public class ProductIndexDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProductType { get; set; } = string.Empty;
        public string InternalCode { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public Guid BrandId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public Guid? CategoryId { get; set; }
        public decimal Stock { get; set; }


        public static Expression<Func<Product, ProductIndexDto>> MapToResponse =>
            p => new ProductIndexDto
            {
                Id = p.Id,
                Name = p.Name,
                InternalCode = p.InternalCode,
                BrandName = p.Brand != null ? p.Brand.Name : string.Empty,
                BrandId = p.BrandId,
                CategoryName = p.Category != null ? p.Category.Name : string.Empty,
                CategoryId = p.CategoryId,
                ProductType = p.ProductType.ToString(),
                PurchasePrice = p.PurchasePrice,
                SellingPrice = p.SellingPrice,
                Stock = p.ProductWarehouses.Sum(pw => pw.Stock)
            };
    }
}
