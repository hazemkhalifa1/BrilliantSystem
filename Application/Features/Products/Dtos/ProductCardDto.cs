using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Products.Dtos
{
    public class ProductCardDto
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
        public decimal Stock { get; set; }

        public List<ProductWarehouseQueryForProductDto> ProductWarehouseDtos { get; set; } = new List<ProductWarehouseQueryForProductDto>();

        public List<TransactionDto> TransactionDtos { get; set; } = new List<TransactionDto>();

        public static Expression<Func<Product, ProductCardDto>> MapToResponse =>
            p => new ProductCardDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                ExternalCode = p.ExternalCode,
                InternalCode = p.InternalCode,
                BrandName = p.Brand != null ? p.Brand.Name : string.Empty,
                ProductType = p.ProductType.ToString(),
                PurchasePrice = p.PurchasePrice,
                SellingPrice = p.SellingPrice,
                TransactionDtos = p.Transactions.Select(t => new TransactionDto
                {
                    Id = t.Id.ToString(),
                    WarehouseName = t.Warehouse.Name,
                    Date = t.DateOfTransaction,
                    Quantity = t.Quantity,
                    TransactionType = t.TransactionType.ToString(),
                    Description = t.Description
                }).ToList(),
                ProductWarehouseDtos = p.ProductWarehouses.Select(pw => new ProductWarehouseQueryForProductDto
                {
                    WarehouseName = pw.Warehouse.Name,
                    Stock = pw.Stock
                }).ToList(),
                Stock = p.ProductWarehouses.Sum(pw => pw.Stock)
            };
    }
}
