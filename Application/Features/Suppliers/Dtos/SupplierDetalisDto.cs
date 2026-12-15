using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Suppliers.Dtos
{
    public class SupplierDetalisDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public PurchaseOrderType SupplierType { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public List<PurchaseOrderForSupplierDto> PurchaseOrders { get; set; } = new List<PurchaseOrderForSupplierDto>();

        public static Expression<Func<Supplier, SupplierDetalisDto>> ToDto =>
            s => new SupplierDetalisDto
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
                PhoneNumber = s.PhoneNumber,
                SupplierType = s.SupplierType,
                Amount = s.Amount,
                PurchaseOrders = s.PurchaseOrders.Select(p => new PurchaseOrderForSupplierDto
                {
                    Id = p.Id,
                    PurchaseOrderNum = p.PurchaseOrderNum,
                    Amount = p.Amount,
                    ArrivedDate = p.ArrivedDate,
                    Payment = p.Payment,
                    Status = p.Status,
                }).ToList()
            };

    }
}
