using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Customers.Responses;

namespace BrilliantSystem.Application.Features.Customers.Commands;

public sealed class UpdateCustomerCommand : ICommand<CustomerResponse>
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
}
