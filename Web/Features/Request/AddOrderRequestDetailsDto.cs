using BrilliantSystem.Web.Services;

namespace BrilliantSystem.Web.Models;

/// <summary>
/// Composite DTO returned by GET api/AddOrderRequest/{requestId}.
/// Mirrors Application.Features.AddOrderRequests.Dtos.AddOrderRequestDto.
/// Used by the AddOrderRequestDetails page.
/// </summary>
public class AddOrderRequestDetailsDto
{
    public RequestDto RequestDto { get; set; } = null!;
    public AddOrderDto OrderDto { get; set; } = null!;
}