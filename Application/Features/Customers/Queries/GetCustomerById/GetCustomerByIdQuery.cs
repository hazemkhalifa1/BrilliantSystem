using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Customers.Responses;

namespace BrilliantSystem.Application.Features.Customers.Queries;

public sealed class GetCustomerByIdQuery : IQuery<CustomerDetailsDto>
{
    public Guid Id { get; set; }
}
