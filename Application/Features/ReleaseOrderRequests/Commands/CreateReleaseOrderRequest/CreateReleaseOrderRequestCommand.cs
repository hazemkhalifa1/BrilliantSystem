using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.CreateReleaseOrderRequest
{
    public record CreateReleaseOrderRequestCommand : ICommand<bool>
    {
        public Guid EmployeeId { get; set; }
        public DateOnly ReleaseDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public Guid CustomerId { get; set; }
        public string? Description { get; set; }
        public List<CreateReleaseOrderItemCommand> AddOrderItemDtos { get; set; } = new List<CreateReleaseOrderItemCommand>();
    }

    public class CreateReleaseOrderItemCommand
    {
        public decimal Quantity { get; set; }
        public decimal? Price { get; set; }
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
    }
}