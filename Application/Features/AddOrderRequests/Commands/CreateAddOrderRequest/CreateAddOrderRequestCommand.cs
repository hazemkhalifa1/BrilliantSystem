using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.CreateAddOrderRequest
{
    public record CreateAddOrderRequestCommand : ICommand<bool>
    {
        public Guid EmployeeId { get; set; }
        public DateOnly ArrivedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public string? Description { get; set; }
        public List<CreateAddOrderItemCommand> AddOrderItemDtos { get; set; } = new List<CreateAddOrderItemCommand>();
    }
}
