using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Customers.Commands;

public sealed class DeleteCustomerCommand : ICommand<bool>
{
    public Guid Id { get; set; }
}
