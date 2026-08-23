using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Customers.Responses;

public class CustomerResponse
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public static Expression<Func<Customer, CustomerResponse>> MapToResponse =>
        c => new CustomerResponse
        {
            Id = c.Id.ToString(),
            Name = c.Name,
            Email = c.Email,
            PhoneNumber = c.PhoneNumber,
            Address = c.Address,
        };
}
