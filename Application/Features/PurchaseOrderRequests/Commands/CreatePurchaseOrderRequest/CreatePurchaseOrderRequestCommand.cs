using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.CreatePurchaseOrderRequest
{
    public record CreatePurchaseOrderRequestCommand : ICommand<bool>
    {
        public Guid EmployeeId { get; set; }
        public Guid? SupplierId { get; set; }
        public IFormFile? File { get; set; }
        public string Payment { get; set; } = string.Empty;
        public PurchaseOrderType PurchaseOrderType { get; set; }
        public DateOnly ArrivedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public string? Description { get; set; }
        public List<CreatePurchaseOrderItemCommand> Items { get; set; } = new();
    }

    public record CreatePurchaseOrderItemCommand
    {
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public Guid ProductId { get; set; }
    }
}