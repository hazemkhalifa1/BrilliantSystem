using BrilliantSystem.Web.Services;

namespace BrilliantSystem.Web.Models;

/// <summary>
/// Composite DTO returned by GET api/ManufacturingOrderRequest/{requestId}.
/// Mirrors Application.Features.ManufacturingOrderRequests.Dtos.ManufacturingOrderRequestDto.
/// Used by the ManufacturingOrderRequestDetails page.
/// </summary>
public class ManufacturingOrderRequestDetailsDto
{
    public RequestDto RequestDto { get; set; } = null!;
    public ManufacturingOrderDto ManufacturingOrderDto { get; set; } = null!;
}