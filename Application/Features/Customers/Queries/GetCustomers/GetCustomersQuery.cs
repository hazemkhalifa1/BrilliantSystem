using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Customers.Responses;

namespace BrilliantSystem.Application.Features.Customers.Queries;

public sealed class GetCustomersQuery : IQuery<IReadOnlyList<CustomerResponse>>
{
    public string? Search { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}
