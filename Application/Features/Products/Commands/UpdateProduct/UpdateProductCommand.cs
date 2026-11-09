using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Dtos;

namespace BrilliantSystem.Application.Features.Products.Commands;

public sealed class UpdateProductCommand : ICommand<bool>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExternalCode { get; set; } = string.Empty;
    public string InternalCode { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public Guid BrandId { get; set; }
    public Guid? CategoryId { get; set; }
    public string ProductType { get; set; } = string.Empty;
    public List<ProductWarehouseCommandForProductDto> ProductWarehouseDtos { get; set; } = new List<ProductWarehouseCommandForProductDto>();

    /// <summary>Ids of the extra products bundled with this one (AdditionalItems).</summary>
    public List<Guid> AdditionalItemIds { get; set; } = new List<Guid>();

    public bool PreservePrice { get; set; }

}
