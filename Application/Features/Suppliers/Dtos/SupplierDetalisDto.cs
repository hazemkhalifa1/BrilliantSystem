using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Suppliers.Dtos
{
    public class SupplierDetalisDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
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
                Amount = s.Amount,
                PurchaseOrders = s.PurchaseOrders.Select(p => new PurchaseOrderForSupplierDto
                {
                    Id = p.Id,
                    ArrivedDate = p.ArrivedDate,
                }).ToList()
            };

    }
}
